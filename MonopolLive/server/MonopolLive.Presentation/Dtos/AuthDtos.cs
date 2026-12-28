using System.ComponentModel.DataAnnotations;

namespace MonopolLive.Presentation.Dtos;

public record RegisterDto(
    [Required, StringLength(20, MinimumLength = 3)] string UserName,
    [Required, EmailAddress] string Email,
    [Required, StringLength(100, MinimumLength = 6)] string Password);

public record LoginDto([Required] string UserName, [Required] string Password);

public record TokenDto(string Token);