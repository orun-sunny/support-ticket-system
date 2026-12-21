using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public class ChangePriorityRequest
{
    public TicketPriority Priority { get; set; }
}
