namespace SupportTicket.Domain.Entities;

public class TicketReply : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string Body { get; set; } = null!;

    public TicketReply() : base(Guid.NewGuid()) { }
}
