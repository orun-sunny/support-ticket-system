using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.DTOs.Tickets;

public class TicketAttachmentDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;

    public static TicketAttachmentDto From(TicketAttachment attachment) => new()
    {
        Id = attachment.Id,
        FileName = attachment.FileName,
        ContentType = attachment.ContentType,
        StoragePath = attachment.StoragePath
    };
}
