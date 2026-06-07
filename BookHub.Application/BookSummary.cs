using BookHub.Domain;

namespace BookHub.Application;

public sealed record BookSummary(
    Guid Id,
    string Title,
    string Author,
    BookFormat Format,
    string FilePath,
    string? CoverPath,
    int PageCount,
    int ChapterCount,
    double PercentageRead,
    int LastPage,
    int LastChapter,
    DateTimeOffset ImportedAt,
    DateTimeOffset LastOpenedAt);
