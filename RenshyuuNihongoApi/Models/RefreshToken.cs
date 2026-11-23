namespace RenshyuuNihongoApi.Models;

public class RefreshToken
{
    public int Id { get; set; }    
    public int UserId { get; set; }
    public User User { get; set; } = default!;
    public string? JwtId { get; set; }
    public bool IsUsed { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiredAt { get; set; }
}