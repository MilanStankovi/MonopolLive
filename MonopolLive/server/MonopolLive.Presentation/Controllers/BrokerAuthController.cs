using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using MonopolLive.Application.Services;
 
namespace MonopolLive.Presentation.Controllers;
 
// RabbitMQ ovde pita ko sme da se poveže i koju partiju sme da prati.
[ApiController]
[Route("api/broker")]
[ApiExplorerSettings(IgnoreApi = true)]
public class BrokerAuthController(GameService games, IOptionsMonitor<JwtBearerOptions> jwtOptions) : ControllerBase
{
    private const string Allow = "allow";
    private const string Deny = "deny";
 
    // Korisničko ime je id korisnika, a lozinka njegov token.
    [HttpPost("user")]
    public async Task<string> CheckUser([FromForm] string username, [FromForm] string? password)
    {
        var parameters = jwtOptions.Get(JwtBearerDefaults.AuthenticationScheme).TokenValidationParameters;
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(password, parameters);
        return Answer(result.IsValid && result.Claims["sub"].ToString() == username);
    }
 
    [HttpPost("vhost")]
    public string CheckVhost() => Allow;
 
    // Klijent sme da prati partiju i čet, a da šalje samo u čet.
    [HttpPost("resource")]
    public string CheckResource([FromForm] string resource, [FromForm] string name, [FromForm] string permission) =>
        Answer((resource, name, permission) switch
        {
            ("queue", _, _) => name.StartsWith("stomp-subscription-"),
            ("exchange", "game.events", "read") => true,
            ("exchange", "chat", "read" or "write") => true,
            _ => false
        });
 
    // Routing key je "game.{id}", a partiju smeju da prate samo njeni članovi.
    [HttpPost("topic")]
    public async Task<string> CheckTopic([FromForm] Guid username, [FromForm(Name = "routing_key")] string routingKey) =>
        Answer(routingKey.StartsWith("game.")
            && Guid.TryParse(routingKey["game.".Length..], out var gameId)
            && await games.IsMemberAsync(username, gameId));
 
    private static string Answer(bool allowed) => allowed ? Allow : Deny;
}
 