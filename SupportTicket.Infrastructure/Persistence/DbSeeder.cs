using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Interfaces;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;
using SupportTicket.Infrastructure.Persistence.Context;

namespace SupportTicket.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher, CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin, cancellationToken))
        {
            return;
        }

        db.Users.Add(new User
        {
            FullName = "System Admin",
            Email = "admin@local",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            Role = UserRole.Admin
        });

        await db.SaveChangesAsync(cancellationToken);
    }
}
