namespace SupportTicket.Domain.Entities;

public class Category : BaseEntity
{
    public Guid? ParentId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Category() : base(Guid.NewGuid()) { }
}
