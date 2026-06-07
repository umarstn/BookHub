using BookHub.Domain;

namespace BookHub.Application;

public sealed record ReaderSnapshot(
    Guid BookId,
    string Title,
    BookFormat Format,
    int Page,
    int Chapter,
    int TotalPages,
    int TotalChapters,
    double PercentageRead,
    string Body);
