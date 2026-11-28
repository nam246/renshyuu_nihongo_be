using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs.User;

public class UserResponseDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string Username { get; set; } = null!;
    public Role Role { get; set; }
    public Level CurrentLevel { get; set; } = Level.N5;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
