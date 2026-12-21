using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public class TicketListDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }

    public static TicketListDto From(Ticket ticket) => new()
    {
        Id = ticket.Id,
        Title = ticket.Title,
        Category = ticket.Category,
        Status = ticket.Status,
        Priority = ticket.Priority,
        CreatedAt = ticket.CreatedAt
    };
}
