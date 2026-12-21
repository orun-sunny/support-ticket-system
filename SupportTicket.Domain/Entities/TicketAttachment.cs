using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public class TicketAttachment : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;

    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public Guid UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;
}
