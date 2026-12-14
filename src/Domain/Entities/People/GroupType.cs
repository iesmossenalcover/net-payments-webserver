namespace Domain.Entities.People;

// Tipus de grup (p. ex. "Professorat", "Altres"). Un grup té com a molt un tipus i un tipus pot tenir molts grups.
public class GroupType : Entity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public DateTimeOffset Created { get; set; } = default!;
}
