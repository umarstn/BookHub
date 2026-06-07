using BookHub.Domain;

namespace BookHub.Application;

public interface IBookContentProvider
{
    Task<string> GetContentAsync(string filePath, BookFormat format, int page, int chapter, CancellationToken cancellationToken);
}
