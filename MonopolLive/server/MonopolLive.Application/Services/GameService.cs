using MonopolLive.Application.Interfaces;
using MonopolLive.Application.Locking;
using MonopolLive.Application.Views;
using MonopolLive.Domain;
using MonopolLive.Domain.Commands;
using MonopolLive.Domain.Events;
using MonopolLive.Domain.Factories;
using MonopolLive.Domain.Games;
using MonopolLive.Domain.Repositories;
 
namespace MonopolLive.Application.Services;
 
public class GameService(
    IGameRepository games,
    IUserRepository users,
    IEventBus eventBus,
    SessionLockManager locks,
    ViewProjection views,
    IEnumerable<IBoardFactory> boardFactories)
{
    public async Task<Guid> CreateAsync(Guid hostId, int maxPlayers, int startCash, string boardType)
    {
        var factory = boardFactories.FirstOrDefault(f => f.BoardType == boardType)
            ?? throw new DomainException("Nepoznata vrsta table.");
 
        var game = new Game(maxPlayers, startCash, factory.CreateBoard(), factory.CreateDecks());
        game.AddPlayer(hostId);
        await games.AddAsync(game);
        return game.Id;
    }
 
    public Task JoinAsync(Guid userId, Guid gameId, bool asSpectator) =>
        ChangeAsync(gameId, game =>
        {
            var player = game.Players.FirstOrDefault(p => p.UserId == userId);
            if (player is not null)
                return player is { IsAway: true, IsBankrupt: false }
                    ? game.Execute(new ReturnToGameCommand(userId))
                    : [];
 
            var canPlay = game.Status == GameStatus.Lobby && game.Players.Count < game.MaxPlayers;
            if (!asSpectator && canPlay)
                return game.AddPlayer(userId);
 
            
            return game.Spectators.Any(s => s.UserId == userId) ? [] : game.AddSpectator(userId);
        });
 
    public Task LeaveAsync(Guid userId, Guid gameId) =>
        ChangeAsync(gameId, game =>
        {
            if (game.Spectators.Any(s => s.UserId == userId))
                return game.RemoveSpectator(userId);
 
            return game.Status == GameStatus.Lobby
                ? game.RemovePlayer(userId)
                : game.Execute(new LeaveGameCommand(userId));
        });
 
    public Task ExecuteAsync(Guid gameId, GameCommand command) =>
        ChangeAsync(gameId, game => game.Execute(command));
 
    public async Task<GameViewDto> GetViewAsync(Guid userId, Guid gameId)
    {
        using var gameLock = await locks.LockAsync(gameId);
 
        var game = await games.GetAsync(gameId) ?? throw new DomainException("Partija ne postoji.");
        var ids = game.Players.Select(p => p.UserId).Concat(game.Spectators.Select(s => s.UserId));
        return views.ForUser(game, userId, await users.GetNamesAsync(ids));
    }
 
    public async Task<IReadOnlyList<GameSummaryDto>> ListAsync()
    {
        var active = await games.ListActiveAsync();
        var names = await users.GetNamesAsync(active.Select(g => g.Players[0].UserId));
        return [.. active.Select(g => views.ToSummary(g, names))];
    }
 
    public async Task<bool> IsMemberAsync(Guid userId, Guid gameId)
    {
        var game = await games.GetAsync(gameId);
        return game is not null
            && (game.Players.Any(p => p.UserId == userId) || game.Spectators.Any(s => s.UserId == userId));
    }
 
    
    private async Task ChangeAsync(Guid gameId, Func<Game, IReadOnlyList<GameEvent>> change)
    {
        using var gameLock = await locks.LockAsync(gameId);
 
        var game = await games.GetAsync(gameId) ?? throw new DomainException("Partija ne postoji.");
        var events = change(game);
        if (events.Count == 0)
            return;
 
        await games.SaveAsync(game, events);
        await eventBus.PublishAsync(events);
    }
}
 