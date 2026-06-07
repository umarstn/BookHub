using BookHub.Domain;

namespace BookHub.Application;

public sealed record BookImportResult(
    string Title,
    string Author,
    BookFormat Format,
    string StoredPath,
    string? CoverPath,
    int PageCount,
    int ChapterCount);
