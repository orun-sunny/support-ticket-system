using SupportTicket.Application.DTOs.Common;

namespace SupportTicket.Application.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(FileUploadDto file, CancellationToken cancellationToken = default);
}
