using SupportTicket.Application.Common;
using SupportTicket.Application.DTOs.Notifications;
using SupportTicket.Application.Interfaces;
using SupportTicket.Application.Interfaces.Repositories;
using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Services;

public class NotificationService(
    INotificationRepository notifications,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : INotificationService
{
    public async Task NotifyAsync(
        Guid userId,
        string title,
        string message,
        Guid? ticketId,
        CancellationToken cancellationToken = default)
    {
        await notifications.AddAsync(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            TicketId = ticketId
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();
        var items = await notifications.GetByUserAsync(currentUser.UserId, cancellationToken);
        return items.Select(NotificationDto.From).ToList();
    }

    public async Task MarkReadAsync(Guid notificationId, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var notification = await notifications.GetByIdAsync(notificationId, cancellationToken)
            ?? throw AppException.NotFound("Notification not found.");

        if (notification.UserId != currentUser.UserId)
        {
            throw AppException.Forbidden("You cannot update this notification.");
        }

        notification.IsRead = true;
        notification.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void EnsureAuthenticated()
    {
        if (!currentUser.IsAuthenticated)
        {
            throw AppException.Unauthorized("Not authenticated.");
        }
    }
}
