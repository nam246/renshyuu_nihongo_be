using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Models;

public class User : BaseModel
{
    public string? Email { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public Role Role { get; set; } = Role.User;
    public Level CurrentLevel { get; set; } = Level.N5;
    public ICollection<Review> Bookmarks { get; set; } = new List<Review>();
}