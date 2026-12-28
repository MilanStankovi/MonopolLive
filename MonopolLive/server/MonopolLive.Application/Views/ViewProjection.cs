using MonopolLive.Domain;
using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Games;
 
namespace MonopolLive.Application.Views;
 
public class ViewProjection
{
    public GameViewDto ForUser(Game game, Guid userId, IReadOnlyDictionary<Guid, string> names)
    {
        var state = ToState(game, names);
 
        if (game.Spectators.Any(s => s.UserId == userId))
            return new SpectatorViewDto(state, [.. game.Players.Select(p => ToStats(game, p))]);
 
        var player = game.Players.FirstOrDefault(p => p.UserId == userId)
            ?? throw new DomainException("Nisi u ovoj partiji.");
 
        
        if (game.Status == GameStatus.Lobby && player == game.Players[0])
            return new HostViewDto(state, game.Players.Count >= 2,
                [.. game.Spectators.Select(s => names[s.UserId])]);
 
        var isMyTrade = game.ActiveTrade?.FromPlayer == userId || game.ActiveTrade?.ToPlayer == userId;
        return new PlayerViewDto(
            state,
            player.Cash,
            player.JailCards,
            player == game.CurrentPlayer ? game.PendingDebt : null,
            isMyTrade ? game.ActiveTrade : null);
    }
 
    public GameSummaryDto ToSummary(Game game, IReadOnlyDictionary<Guid, string> names) =>
        new(game.Id, names[game.Players[0].UserId], game.Players.Count, game.MaxPlayers, game.Status.ToString());
 
    private static GameStateDto ToState(Game game, IReadOnlyDictionary<Guid, string> names) =>
        new(game.Id,
            game.Status.ToString(),
            game.Board.Type,
            game.MaxPlayers,
            game.StartCash,
            game.IsPaused,
            game.TurnState.GetType().Name,
            game.Status == GameStatus.InProgress ? game.CurrentPlayer.UserId : null,
            game.LastRoll,
            game.WinnerId,
            game.Version,
            [.. game.Players.Select(p =>
                new PlayerDto(p.UserId, names[p.UserId], p.Position, p.InJail, p.IsBankrupt, p.IsAway))],
            [.. game.Board.Spaces.Select(ToSpace)]);
 
    private static SpaceDto ToSpace(Space space)
    {
        var ownable = space as OwnableSpace;
        var street = space as PropertySpace;
        return new SpaceDto(space.Index, space.Name, space.GetType().Name, street?.ColorGroup,
            ownable?.Price, ownable?.OwnerId, street?.Houses ?? 0, ownable?.IsMortgaged ?? false);
    }
 
    private static PlayerStatsDto ToStats(Game game, Player player)
    {
        var owned = game.Board.Spaces.OfType<OwnableSpace>().Where(s => s.OwnerId == player.UserId).ToList();
        return new PlayerStatsDto(player.UserId, player.Cash,
            owned.Sum(s => s.Price), owned.OfType<PropertySpace>().Sum(s => s.Houses));
    }
}
 