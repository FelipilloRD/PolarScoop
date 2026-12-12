using IceCreamShop.Application.Dtos;
using IceCreamShop.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamShop.Api.Controllers;

/// <summary>
/// Entrada del sistema: login y logout. Son los unicos endpoints sin token.
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);

        return Ok(response);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var header = Request.Headers.Authorization.ToString();
        var token = header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header[7..].Trim() : string.Empty;

        _authService.Logout(token);

        return NoContent();
    }
}
