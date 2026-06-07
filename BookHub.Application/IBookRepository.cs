using BookHub.Domain;

namespace BookHub.Application;

public interface IBookRepository
{
    Task<IReadOnlyList<BookSummary>> SearchAsync(string searchText, BookSortMode sortMode, CancellationToken cancellationToken);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Book> AddAsync(Book book, string authorName, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task SaveProgressAsync(Guid bookId, int page, int chapter, double percentageRead, CancellationToken cancellationToken);
    Task AddBookmarkAsync(Guid bookId, string title, int page, int chapter, CancellationToken cancellationToken);
    Task AddAnnotationAsync(Guid bookId, AnnotationKind kind, string content, string? selectedText, int page, int chapter, CancellationToken cancellationToken);
}
