using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Interfaces;
using SupportTicket.Infrastructure.Persistence;
using SupportTicket.Infrastructure.Persistence.Context;

namespace SupportTicket.API.Extensions;

public class DatabaseInitializer(IServiceProvider services, ILogger<DatabaseInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.MigrateAsync(cancellationToken);
        await DbSeeder.SeedAsync(db, hasher, cancellationToken);
        logger.LogInformation("Database migrated and seeded.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
