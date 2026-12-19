using RenshyuuNihongoApi.DTOs.User;

namespace RenshyuuNihongoApi.DTOs.Auth;

public class JWTLoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}