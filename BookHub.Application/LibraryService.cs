using BookHub.Domain;

namespace BookHub.Application;

public sealed class LibraryService(IBookRepository books, IBookImportService importer)
{
    public Task<IReadOnlyList<BookSummary>> GetBooksAsync(string searchText, BookSortMode sortMode, CancellationToken cancellationToken)
        => books.SearchAsync(searchText, sortMode, cancellationToken);

    public async Task ImportAsync(IEnumerable<string> sourcePaths, CancellationToken cancellationToken)
    {
        foreach (var sourcePath in sourcePaths.Where(path => !string.IsNullOrWhiteSpace(path)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var result = await importer.ImportAsync(sourcePath, cancellationToken);
            var book = new Book
            {
                Title = result.Title,
                FilePath = result.StoredPath,
                CoverPath = result.CoverPath,
                Format = result.Format,
                PageCount = result.PageCount,
                ChapterCount = result.ChapterCount,
                Publisher = "Imported",
                Language = "fr",
                Description = $"Imported {result.Format} document from local storage."
            };

            await books.AddAsync(book, result.Author, cancellationToken);
        }
    }

    public Task DeleteAsync(Guid bookId, CancellationToken cancellationToken)
        => books.DeleteAsync(bookId, cancellationToken);
}
