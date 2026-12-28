using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonopolLive.Application.Services;
using MonopolLive.Application.Views;
using MonopolLive.Presentation.Dtos;
using MonopolLive.Presentation.Security;

namespace MonopolLive.Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/games")]
public class GamesController(GameService games) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<GameCreatedDto>> Create(CreateGameDto dto) =>
        new GameCreatedDto(await games.CreateAsync(User.GetId(), dto.MaxPlayers, dto.StartCash, dto.BoardType));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameSummaryDto>>> List() =>
        Ok(await games.ListAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameViewDto>> Get(Guid id) =>
        await games.GetViewAsync(User.GetId(), id);

    [HttpPost("{id:guid}/join")]
    public async Task<IActionResult> Join(Guid id, JoinGameDto dto)
    {
        await games.JoinAsync(User.GetId(), id, dto.AsSpectator);
        return NoContent();
    }

    [HttpPost("{id:guid}/leave")]
    public async Task<IActionResult> Leave(Guid id)
    {
        await games.LeaveAsync(User.GetId(), id);
        return NoContent();
    }
}