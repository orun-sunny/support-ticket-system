using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public class TicketAssignment : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid AgentId { get; set; }
    public Guid AssignedById { get; set; }
    public AssignmentStatus Status { get; set; } = AssignmentStatus.Pending;
    public string? Note { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? RespondedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    public TicketAssignment() : base(Guid.NewGuid()) { }
}
