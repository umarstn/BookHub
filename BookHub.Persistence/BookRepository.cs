using BookHub.Application;
using BookHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookHub.Persistence;

public sealed class BookRepository(BookHubDbContext db) : IBookRepository
{
    public async Task<IReadOnlyList<BookSummary>> SearchAsync(string searchText, BookSortMode sortMode, CancellationToken cancellationToken)
    {
        var normalizedSearch = searchText.Trim();
        var query = db.Books
            .AsNoTracking()
            .Include(book => book.Authors).ThenInclude(link => link.Author)
            .Include(book => book.ReadingProgress)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            query = query.Where(book =>
                EF.Functions.Like(book.Title, $"%{normalizedSearch}%")
                || book.Authors.Any(link => EF.Functions.Like(link.Author.Name, $"%{normalizedSearch}%")));
        }

        query = sortMode switch
        {
            BookSortMode.Title => query.OrderBy(book => book.Title),
            BookSortMode.Author => query.OrderBy(book => book.Authors.Select(link => link.Author.Name).FirstOrDefault()),
            BookSortMode.Progress => query.OrderByDescending(book => book.ReadingProgress != null ? book.ReadingProgress.PercentageRead : 0),
            BookSortMode.Format => query.OrderBy(book => book.Format).ThenBy(book => book.Title),
            _ => query.OrderByDescending(book => book.LastOpenedAt)
        };

        return await query
            .Select(book => new BookSummary(
                book.Id,
                book.Title,
                book.Authors.Select(link => link.Author.Name).FirstOrDefault() ?? "Unknown",
                book.Format,
                book.FilePath,
                book.CoverPath,
                book.PageCount,
                book.ChapterCount,
                book.ReadingProgress != null ? book.ReadingProgress.PercentageRead : 0,
                book.ReadingProgress != null ? book.ReadingProgress.LastPage : 1,
                book.ReadingProgress != null ? book.ReadingProgress.LastChapter : 1,
                book.ImportedAt,
                book.LastOpenedAt))
            .ToListAsync(cancellationToken);
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Books
            .Include(book => book.Authors).ThenInclude(link => link.Author)
            .Include(book => book.ReadingProgress)
            .Include(book => book.Bookmarks)
            .Include(book => book.Annotations)
            .FirstOrDefaultAsync(book => book.Id == id, cancellationToken);

    public async Task<Book> AddAsync(Book book, string authorName, CancellationToken cancellationToken)
    {
        var normalizedAuthor = string.IsNullOrWhiteSpace(authorName) ? "Unknown" : authorName.Trim();
        var author = await db.Authors.FirstOrDefaultAsync(item => item.Name == normalizedAuthor, cancellationToken)
            ?? new Author { Name = normalizedAuthor };

        book.ReadingProgress = new ReadingProgress
        {
            BookId = book.Id,
            LastPage = 1,
            LastChapter = 1,
            PercentageRead = 0
        };
        book.Authors.Add(new BookAuthor { Book = book, Author = author });
        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await db.Books.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (book is null)
        {
            return;
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveProgressAsync(Guid bookId, int page, int chapter, double percentageRead, CancellationToken cancellationToken)
    {
        var progress = await db.ReadingProgress.FirstOrDefaultAsync(item => item.BookId == bookId, cancellationToken);
        if (progress is null)
        {
            progress = new ReadingProgress { BookId = bookId };
            db.ReadingProgress.Add(progress);
        }

        progress.LastPage = page;
        progress.LastChapter = chapter;
        progress.PercentageRead = percentageRead;
        progress.UpdatedAt = DateTimeOffset.UtcNow;

        var book = await db.Books.FirstOrDefaultAsync(item => item.Id == bookId, cancellationToken);
        if (book is not null)
        {
            book.LastOpenedAt = DateTimeOffset.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddBookmarkAsync(Guid bookId, string title, int page, int chapter, CancellationToken cancellationToken)
    {
        db.Bookmarks.Add(new Bookmark
        {
            BookId = bookId,
            Title = string.IsNullOrWhiteSpace(title) ? $"Page {page}" : title.Trim(),
            Page = page,
            Chapter = chapter
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAnnotationAsync(Guid bookId, AnnotationKind kind, string content, string? selectedText, int page, int chapter, CancellationToken cancellationToken)
    {
        db.Annotations.Add(new Annotation
        {
            BookId = bookId,
            Kind = kind,
            Content = content.Trim(),
            SelectedText = selectedText,
            Page = page,
            Chapter = chapter
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
