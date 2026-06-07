namespace BookHub.Application;

public interface IBookImportService
{
    Task<BookImportResult> ImportAsync(string sourcePath, CancellationToken cancellationToken);
}
