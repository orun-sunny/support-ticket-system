using SupportTicket.Application.DTOs.Users;

namespace SupportTicket.Application.DTOs.Auth;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
}
