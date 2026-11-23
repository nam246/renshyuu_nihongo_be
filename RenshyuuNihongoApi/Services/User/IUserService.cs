using RenshyuuNihongoApi.DTOs.User;

namespace RenshyuuNihongoApi.Services.User;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken ct);
    Task<RenshyuuNihongoApi.Models.User?> GetByUsernameAsync(string username, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
