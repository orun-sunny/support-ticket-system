using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Interfaces.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Infrastructure.Persistence.Context;

namespace SupportTicket.Infrastructure.Repositories;

public class NotificationRepository(AppDbContext db) : INotificationRepository
{
    public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default)
        => await db.Notifications.AddAsync(notification, cancellationToken);

    public async Task<IReadOnlyList<Notification>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => db.Notifications.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
}
