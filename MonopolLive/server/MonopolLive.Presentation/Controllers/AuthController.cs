using Microsoft.AspNetCore.Mvc;
using MonopolLive.Application.Services;
using MonopolLive.Presentation.Dtos;

namespace MonopolLive.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        await auth.RegisterAsync(dto.UserName, dto.Email, dto.Password);
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        var token = await auth.LoginAsync(dto.UserName, dto.Password);
        if (token is null)
            return Unauthorized(new { message = "Pogrešno korisničko ime ili lozinka." });

        return new TokenDto(token);
    }
}