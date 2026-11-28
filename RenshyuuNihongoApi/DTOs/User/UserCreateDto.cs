using System.ComponentModel.DataAnnotations;
using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs.User;

public class UserCreateDto
{
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username chỉ gồm chữ, số và dấu gạch dưới")]
    public required string Username { get; set; }

    [Required, StringLength(72, MinimumLength = 8)]
    public required string Password { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    [EnumDataType(typeof(Level))]
    public Level CurrentLevel { get; set; } = Level.N5;
}