namespace BookHub.Domain;

public sealed class ReadingProgress
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int LastPage { get; set; } = 1;
    public int LastChapter { get; set; } = 1;
    public double PercentageRead { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
