using SupportTicket.Application.DTOs.Replies;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public class TicketDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public bool IsCancelled { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid? AssignedAgentId { get; set; }
    public string? AssignedAgentName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public IReadOnlyList<TicketAttachmentDto> Attachments { get; set; } = [];
    public IReadOnlyList<ReplyDto> Replies { get; set; } = [];
    public int? RatingScore { get; set; }
    public string? RatingComment { get; set; }

    public static TicketDto From(Ticket ticket) => new()
    {
        Id = ticket.Id,
        Title = ticket.Title,
        Description = ticket.Description,
        Category = ticket.Category,
        Status = ticket.Status,
        Priority = ticket.Priority,
        IsCancelled = ticket.IsCancelled,
        CustomerId = ticket.CustomerId,
        CustomerName = ticket.Customer?.FullName ?? string.Empty,
        AssignedAgentId = ticket.AssignedAgentId,
        AssignedAgentName = ticket.AssignedAgent?.FullName,
        CreatedAt = ticket.CreatedAt,
        UpdatedAt = ticket.UpdatedAt,
        Attachments = ticket.Attachments.Select(TicketAttachmentDto.From).ToList(),
        Replies = ticket.Replies.OrderBy(r => r.CreatedAt).Select(ReplyDto.From).ToList(),
        RatingScore = ticket.Rating?.Score,
        RatingComment = ticket.Rating?.Comment
    };
}
