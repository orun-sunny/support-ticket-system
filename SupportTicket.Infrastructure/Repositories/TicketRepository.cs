using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Interfaces.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;
using SupportTicket.Infrastructure.Persistence.Context;

namespace SupportTicket.Infrastructure.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    private IQueryable<Ticket> Details()
        => db.Tickets
            .Include(t => t.Customer)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Attachments)
            .Include(t => t.Replies).ThenInclude(r => r.Author)
            .Include(t => t.Rating);

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => db.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<Ticket?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        => Details().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
        => await db.Tickets.AddAsync(ticket, cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
        => await db.Tickets
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetAssignedToAgentAsync(Guid agentId, CancellationToken cancellationToken = default)
        => await db.Tickets
            .Where(t => t.AssignedAgentId == agentId &&
                        t.Status != TicketStatus.Resolved &&
                        t.Status != TicketStatus.Closed)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetHandledByAgentAsync(Guid agentId, CancellationToken cancellationToken = default)
        => await db.Tickets
            .Where(t => t.AssignedAgentId == agentId &&
                        (t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken cancellationToken = default)
        => await db.Tickets
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
}
