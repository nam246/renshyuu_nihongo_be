using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs.User;
using RenshyuuNihongoApi.Services.Vocabulary;

namespace RenshyuuNihongoApi.Services.User;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly ILogger<VocabularyService> _logger;
    public UserService(AppDbContext context, ILogger<VocabularyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<RenshyuuNihongoApi.Models.User?> GetByUsernameAsync(string username, CancellationToken ct) =>
        _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Email == email || u.Username == dto.Username, ct))
            throw new Exception("Email or username already exists");

        var user = new RenshyuuNihongoApi.Models.User
        {
            CurrentLevel =  dto.CurrentLevel,
            Email = email,
            Username = dto.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        await _context.Users.AddAsync(user, ct);
        await _context.SaveChangesAsync(ct);

        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            CurrentLevel =  user.CurrentLevel,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowsAffected = await _context.Vocabularies
            .Where(v => v.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return rowsAffected > 0;
    }
}