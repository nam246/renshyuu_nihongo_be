using Microsoft.AspNetCore.Mvc;
using RenshyuuNihongoApi.DTOs.User;
using RenshyuuNihongoApi.Services.User;

namespace RenshyuuNihongoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create(UserCreateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message }); // 409
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> Get(Guid id)
    {
        throw new NotImplementedException();
    }
}