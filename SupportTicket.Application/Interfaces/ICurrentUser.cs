using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Interfaces;

public interface ICurrentUser
{
    Guid UserId { get; }
    UserRole Role { get; }
    bool IsAuthenticated { get; }
}
