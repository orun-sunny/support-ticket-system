using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public class Ticket : BaseEntity
{
    public string TicketNumber { get; set; } = null!;
    public Guid CustomerId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? AssignedAgentId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public CloseReason? CloseReason { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public Ticket() : base(Guid.NewGuid()) { }
}
