using SupportTicket.Application.DTOs.Notifications;

namespace SupportTicket.Application.Interfaces;

public interface INotificationService
{
    Task NotifyAsync(Guid userId, string title, string message, Guid? ticketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDto>> GetMineAsync(CancellationToken cancellationToken = default);
    Task MarkReadAsync(Guid notificationId, CancellationToken cancellationToken = default);
}
