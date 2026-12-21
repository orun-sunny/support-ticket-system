using SupportTicket.Application.Interfaces;
using SupportTicket.Infrastructure.Persistence.Context;

namespace SupportTicket.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => db.SaveChangesAsync(cancellationToken);
}
