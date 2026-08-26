using BookHub.Domain;

namespace BookHub.Application;

public sealed class ReaderService(IBookRepository books, IBookContentProvider contentProvider)
{
    public async Task<ReaderSnapshot?> OpenAsync(Guid bookId, CancellationToken cancellationToken, int? page = null, int? chapter = null)
    {
        var book = await books.GetByIdAsync(bookId, cancellationToken);
        if (book is null)
        {
            return null;
        }

        var progress = book.ReadingProgress ?? new ReadingProgress { BookId = book.Id };
        string body;

        try
        {
            body = await contentProvider.GetContentAsync(
                book.FilePath, 
                book.Format, 
                page ?? progress.LastPage,
                chapter ?? progress.LastChapter,
                cancellationToken);
        }
        catch (Exception ex)
        {
            body = $"This book's file is unavailable. Re-import it from the Import button to continue.\n\nDetails: {ex.Message}";
        }

        return new ReaderSnapshot(
            book.Id,
            book.Title,
            book.Format,
            page ?? progress.LastPage,
            chapter ?? progress.LastChapter,
            Math.Max(book.PageCount, 1),
            Math.Max(book.ChapterCount, 1),
            progress.PercentageRead,
            body);
    }

    public Task SaveProgressAsync(Guid bookId, int page, int chapter, int totalPages, CancellationToken cancellationToken)
    {
        var safeTotal = Math.Max(totalPages, 1);
        var safePage = Math.Clamp(page, 1, safeTotal);
        var percentage = Math.Round(safePage / (double)safeTotal * 100d, 1);
        return books.SaveProgressAsync(bookId, safePage, Math.Max(chapter, 1), percentage, cancellationToken);
    }

    public Task AddBookmarkAsync(Guid bookId, string title, int page, int chapter, CancellationToken cancellationToken)
        => books.AddBookmarkAsync(bookId, title, page, chapter, cancellationToken);

    public Task AddAnnotationAsync(Guid bookId, AnnotationKind kind, string content, string? selectedText, int page, int chapter, CancellationToken cancellationToken)
        => books.AddAnnotationAsync(bookId, kind, content, selectedText, page, chapter, cancellationToken);
}
