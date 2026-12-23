using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid RecipientId { get; set; }
    public Guid TicketId { get; set; }
    public NotificationType Type { get; set; }
    public string Message { get; set; } = null!;
    public DateTime? ReadAt { get; set; }

    public Notification() : base(Guid.NewGuid()) { }
}
