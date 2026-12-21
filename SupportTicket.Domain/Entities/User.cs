using SupportTicket.Domain.Common;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;

    public ICollection<Ticket> CreatedTickets { get; set; } = [];
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<TicketReply> Replies { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<TicketRating> Ratings { get; set; } = [];
    public ICollection<TicketAttachment> Attachments { get; set; } = [];
}
