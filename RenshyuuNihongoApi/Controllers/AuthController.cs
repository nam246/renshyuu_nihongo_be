using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using RenshyuuNihongoApi.DTOs.Auth;
using RenshyuuNihongoApi.DTOs.User;
using RenshyuuNihongoApi.Services.Auth;
using RenshyuuNihongoApi.Services.User;

namespace RenshyuuNihongoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService,  IUserService userService)
    {
        _authService  = authService;
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] JWTLoginRequestDto loginRequest, CancellationToken cancellationToken)
    {
        return Ok(await _authService.JWTLoginAsync(loginRequest, cancellationToken));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserCreateDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _userService.CreateAsync(dto, cancellationToken));
    }
}