using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public class TicketRating : BaseEntity
{
    public int Score { get; set; }
    public string? Comment { get; set; }

    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;
}
