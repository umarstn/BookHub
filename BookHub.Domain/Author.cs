namespace BookHub.Domain;

public sealed class Author
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public ICollection<BookAuthor> Books { get; set; } = [];
}
