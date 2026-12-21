using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.DTOs.Notifications;

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public Guid? TicketId { get; set; }
    public DateTime CreatedAt { get; set; }

    public static NotificationDto From(Notification notification) => new()
    {
        Id = notification.Id,
        Title = notification.Title,
        Message = notification.Message,
        IsRead = notification.IsRead,
        TicketId = notification.TicketId,
        CreatedAt = notification.CreatedAt
    };
}
