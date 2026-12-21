using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public class TicketReply : BaseEntity
{
    public string Message { get; set; } = string.Empty;

    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
}
