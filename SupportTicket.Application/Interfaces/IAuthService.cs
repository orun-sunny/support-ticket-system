using SupportTicket.Application.DTOs.Auth;
using SupportTicket.Application.DTOs.Users;

namespace SupportTicket.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> GetProfileAsync(CancellationToken cancellationToken = default);
}
