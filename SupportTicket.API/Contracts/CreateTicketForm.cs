using SupportTicket.Domain.Enums;

namespace SupportTicket.API.Contracts;

public class CreateTicketForm
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public IFormFileCollection? Attachments { get; set; }
}
