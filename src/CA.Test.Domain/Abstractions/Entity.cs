namespace CA.Test.Domain.Abstractions;

public class Entity<TId>
{
    public TId Id { get; set; } = default!;
}