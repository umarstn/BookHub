using BookHub.Domain;

namespace BookHub.Application;

public sealed class LibraryService(IBookRepository books, IBookImportService importer)
{
    public Task<IReadOnlyList<BookSummary>> GetBooksAsync(string searchText, BookSortMode sortMode, CancellationToken cancellationToken)
        => books.SearchAsync(searchText, sortMode, cancellationToken);

    public async Task<int> ImportAsync(IEnumerable<string> sourcePaths, CancellationToken cancellationToken)
    {
        var importedCount = 0;
        foreach (var sourcePath in sourcePaths.Where(path => !string.IsNullOrWhiteSpace(path)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var result = await importer.ImportAsync(sourcePath, cancellationToken);
            var existingBooks = await books.SearchAsync(result.Title, BookSortMode.Title, cancellationToken);
            if (existingBooks.Any(book =>
                    book.Format == result.Format
                    && string.Equals(book.Title, result.Title, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(book.Author, result.Author, StringComparison.OrdinalIgnoreCase)))
            {
                File.Delete(result.StoredPath);
                if (!string.IsNullOrWhiteSpace(result.CoverPath))
                {
                    File.Delete(result.CoverPath);
                }

                continue;
            }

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
            importedCount++;
        }

        return importedCount;
    }

    public Task DeleteAsync(Guid bookId, CancellationToken cancellationToken)
        => books.DeleteAsync(bookId, cancellationToken);
}
