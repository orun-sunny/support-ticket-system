namespace SupportTicket.Domain.Entities;

public class Attachment : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid? ReplyId { get; set; }
    public Guid UploadedById { get; set; }
    public string FileName { get; set; } = null!;
    public string StorageKey { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long SizeBytes { get; set; }

    public Attachment() : base(Guid.NewGuid()) { }
}
