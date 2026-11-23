using RenshyuuNihongoApi.DTOs.Auth;
using RenshyuuNihongoApi.DTOs.User;

namespace RenshyuuNihongoApi.Services.Auth;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterRequestDto registerRequestDto, CancellationToken ct);
    Task<JWTLoginResponseDto?> JWTLoginAsync(JWTLoginRequestDto jwtLoginRequestDto, CancellationToken ct);
    Task LogoutAsync();

    Task RecoverPasswordAsync()
    {
        return Task.CompletedTask;
    }

    Task ChangePasswordAsync()
    {
        return Task.CompletedTask;
    }

    Task TwoFactorAuthAsync(string username, string oldPassword, string newPassword)
    {
        return Task.CompletedTask;
    }
}