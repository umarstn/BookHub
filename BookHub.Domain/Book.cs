namespace BookHub.Domain;

public sealed class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Description { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string? CoverPath { get; set; }
    public BookFormat Format { get; set; }
    public string Language { get; set; } = "fr";
    public string Publisher { get; set; } = "Unknown";
    public int PageCount { get; set; }
    public int ChapterCount { get; set; }
    public DateTimeOffset ImportedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset LastOpenedAt { get; set; } = DateTimeOffset.UtcNow;
    public ReadingProgress? ReadingProgress { get; set; }
    public ICollection<BookAuthor> Authors { get; set; } = [];
    public ICollection<Bookmark> Bookmarks { get; set; } = [];
    public ICollection<Annotation> Annotations { get; set; } = [];
}
