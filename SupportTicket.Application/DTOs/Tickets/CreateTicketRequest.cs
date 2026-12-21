using SupportTicket.Application.DTOs.Common;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public IReadOnlyList<FileUploadDto> Attachments { get; set; } = [];
}
