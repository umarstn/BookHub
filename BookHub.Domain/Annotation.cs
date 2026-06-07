namespace BookHub.Domain;

public sealed class Annotation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public AnnotationKind Kind { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? SelectedText { get; set; }
    public int Page { get; set; } = 1;
    public int Chapter { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
