using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.DTOs.Ratings;

public class RatingDto
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }

    public static RatingDto From(TicketRating rating) => new()
    {
        Id = rating.Id,
        TicketId = rating.TicketId,
        Score = rating.Score,
        Comment = rating.Comment
    };
}
