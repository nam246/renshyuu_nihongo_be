namespace RenshyuuNihongoApi.DTOs.Auth;

public class JWTLoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } =  string.Empty;
}