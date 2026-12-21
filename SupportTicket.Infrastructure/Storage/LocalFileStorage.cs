using Microsoft.Extensions.Hosting;
using SupportTicket.Application.DTOs.Common;
using SupportTicket.Application.Interfaces;

namespace SupportTicket.Infrastructure.Storage;

public class LocalFileStorage(IHostEnvironment environment) : IFileStorage
{
    public async Task<string> SaveAsync(FileUploadDto file, CancellationToken cancellationToken = default)
    {
        var uploads = Path.Combine(environment.ContentRootPath, "uploads");
        Directory.CreateDirectory(uploads);

        var storedName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var fullPath = Path.Combine(uploads, storedName);

        await using var stream = File.Create(fullPath);
        await file.Content.CopyToAsync(stream, cancellationToken);

        return Path.Combine("uploads", storedName).Replace('\\', '/');
    }
}
