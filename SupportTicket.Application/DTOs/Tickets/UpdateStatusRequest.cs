using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public class UpdateStatusRequest
{
    public TicketStatus Status { get; set; }
}
