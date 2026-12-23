namespace SupportTicket.Domain.Entities;

public class TicketRating : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid AgentId { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }

    public TicketRating() : base(Guid.NewGuid()) { }
}
