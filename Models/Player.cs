namespace klottr.Models;

public record Player
{
    public Guid Id { get; } = Guid.NewGuid();
    public required string Name { get; init; }
}
