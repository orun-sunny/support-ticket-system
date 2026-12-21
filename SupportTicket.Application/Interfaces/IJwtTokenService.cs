using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
