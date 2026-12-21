using SupportTicket.Application.Common;
using SupportTicket.Application.DTOs.Auth;
using SupportTicket.Application.DTOs.Users;
using SupportTicket.Application.Interfaces;
using SupportTicket.Application.Interfaces.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwt,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppException("Full name, email, and password are required.");
        }

        if (request.Role is not UserRole.Customer and not UserRole.SupportAgent)
        {
            throw new AppException("Only Customer or Support Agent can register.");
        }

        if (await users.EmailExistsAsync(request.Email.Trim(), cancellationToken))
        {
            throw AppException.Conflict("Email is already registered.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password),
            Phone = request.Phone?.Trim(),
            Role = request.Role
        };

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            Token = jwt.CreateToken(user),
            User = UserDto.From(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim(), cancellationToken)
            ?? throw AppException.Unauthorized("Invalid email or password.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw AppException.Unauthorized("Invalid email or password.");
        }

        return new AuthResponse
        {
            Token = jwt.CreateToken(user),
            User = UserDto.From(user)
        };
    }

    public async Task<UserDto> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        var user = await GetCurrentUserAsync(cancellationToken);
        return UserDto.From(user);
    }

    public async Task<UserDto> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new AppException("Full name is required.");
        }

        var user = await GetCurrentUserAsync(cancellationToken);
        user.FullName = request.FullName.Trim();
        user.Phone = request.Phone?.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return UserDto.From(user);
    }

    private async Task<User> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
        {
            throw AppException.Unauthorized("Not authenticated.");
        }

        return await users.GetByIdAsync(currentUser.UserId, cancellationToken)
            ?? throw AppException.NotFound("User not found.");
    }
}
