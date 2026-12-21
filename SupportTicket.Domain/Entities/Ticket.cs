using SupportTicket.Domain.Common;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public class Ticket : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public bool IsCancelled { get; set; }

    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public Guid? AssignedAgentId { get; set; }
    public User? AssignedAgent { get; set; }

    public ICollection<TicketAttachment> Attachments { get; set; } = [];
    public ICollection<TicketReply> Replies { get; set; } = [];
    public TicketRating? Rating { get; set; }
}
