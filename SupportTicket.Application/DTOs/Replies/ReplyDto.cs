using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.DTOs.Replies;

public class ReplyDto
{
    public Guid Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static ReplyDto From(TicketReply reply) => new()
    {
        Id = reply.Id,
        Message = reply.Message,
        AuthorId = reply.AuthorId,
        AuthorName = reply.Author?.FullName ?? string.Empty,
        CreatedAt = reply.CreatedAt
    };
}
