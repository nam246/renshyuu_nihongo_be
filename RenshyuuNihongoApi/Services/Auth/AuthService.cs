using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using RenshyuuNihongoApi.DTOs.User;
using RenshyuuNihongoApi.Services.User;
using RenshyuuNihongoApi.DTOs.Auth;

namespace RenshyuuNihongoApi.Services.Auth;

public class JWTSettings
{
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public string SigningKey { get; set; } = default!;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
}

public class JWTService : IJWTService
{
    private readonly JWTSettings _jwt;
    private readonly SigningCredentials _credentials;
    private readonly JwtSecurityTokenHandler _handler = new();

    public JWTService(IOptions<JWTSettings> options)
    {
        _jwt = options.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        _credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    public string CreateAccessToken(RenshyuuNihongoApi.Models.User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenExpirationMinutes),
            SigningCredentials = credentials,
        };
        
        var token = _handler.CreateToken(tokenDescriptor);
        var jwtToken = _handler.WriteToken(token);

        return jwtToken;
    }

    public string GenerateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string HashToken(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

public class AuthService : IAuthService
{
    private readonly ILogger<AuthService> _logger;
    private readonly IJWTService _jwtService;
    private readonly IUserService _userService;

    public AuthService(IJWTService jwtService, IUserService userService, ILogger<AuthService> logger)
    {
        _jwtService = jwtService;
        _userService = userService;
        _logger = logger;
    }

    public async Task<JWTLoginResponseDto?> JWTLoginAsync(
        JWTLoginRequestDto jwtLoginRequestDto,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetByUsernameAsync(jwtLoginRequestDto.Username, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(jwtLoginRequestDto.Password, user.Password))
        {
            _logger.LogWarning("Failed login attempt for {Username}", jwtLoginRequestDto.Username);
            return null;
        }

        return new JWTLoginResponseDto
        {
            AccessToken = _jwtService.CreateAccessToken(user),
            User = new UserResponseDto
            {
                Id = user.Id,
                CurrentLevel = user.CurrentLevel,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
            }
        };
    }

    public Task LogoutAsync()
    {
        throw new NotImplementedException();
    }

    public Task<UserResponseDto> RegisterAsync(RegisterRequestDto registerRequestDto, CancellationToken ct)
    {
        return _userService.CreateAsync(registerRequestDto, ct);
    }

    public Task ChangePasswordAsync(string username, string oldPassword, string newPassword)
    {
        throw new NotImplementedException();
    }
}