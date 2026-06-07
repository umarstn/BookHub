namespace BookHub.Domain;

public sealed class Bookmark
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public int Chapter { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
