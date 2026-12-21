namespace SupportTicket.Application.DTOs.Ratings;

public class CreateRatingRequest
{
    public int Score { get; set; }
    public string? Comment { get; set; }
}
