using System.ComponentModel.DataAnnotations;

namespace RenshyuuNihongoApi.DTOs.User;

public class UserCreateDto
{
    [Required, EmailAddress] public required string Email { get; set; }

    [Required] public required string Username { get; set; }

    [Required, MinLength(6)] public required string Password { get; set; }

    public string? Name { get; set; } = string.Empty;
}