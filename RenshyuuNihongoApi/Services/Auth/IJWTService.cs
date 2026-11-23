namespace RenshyuuNihongoApi.Services.Auth;

public interface IJWTService
{ 
    string CreateAccessToken(RenshyuuNihongoApi.Models.User user);
    string GenerateRefreshToken();
    string HashToken(string token);
}