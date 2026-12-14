namespace Domain.Entities.People;

public class Group : Entity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public DateTimeOffset Created { get; set; } = default!;

    public int Order;

    public long? ParentId { get; set; }
    public Group? Parent { get; set; }

    // Tipus del grup (opcional): un grup només en pot tenir un.
    public long? GroupTypeId { get; set; }
    public GroupType? GroupType { get; set; }
}