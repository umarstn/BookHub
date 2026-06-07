namespace BookHub.Domain;

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DisplayName { get; set; } = "Local Reader";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
