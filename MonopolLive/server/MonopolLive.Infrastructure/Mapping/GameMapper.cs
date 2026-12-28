using System.Text.Json;
using MonopolLive.Domain.Boards;
using MonopolLive.Domain.Cards;
using MonopolLive.Domain.Events;
using MonopolLive.Domain.Factories;
using MonopolLive.Domain.Games;
using MonopolLive.Domain.States;
using MonopolLive.Infrastructure.Entities;
 
namespace MonopolLive.Infrastructure.Mapping;
 
public class GameMapper(IEnumerable<IBoardFactory> boardFactories)
{
    public Game ToDomain(GameEntity entity)
    {
        var factory = boardFactories.First(f => f.BoardType == entity.BoardType);
        var board = factory.CreateBoard();
 
        foreach (var state in entity.Properties)
        {
            var space = (OwnableSpace)board.Spaces[state.SpaceIndex];
            space.Restore(state.OwnerId, state.IsMortgaged);
            if (space is PropertySpace street)
                street.RestoreHouses(state.Houses);
        }
 
        var data = new GameData(
            entity.Id,
            Enum.Parse<GameStatus>(entity.Status),
            entity.MaxPlayers,
            entity.StartCash,
            entity.CurrentPlayerIndex,
            ToTurnState(entity.TurnPhase),
            entity.LastRoll,
            entity.DoublesCount,
            entity.DebtAmount is { } amount ? new Debt(amount, entity.DebtCreditorId) : null,
            entity.ActiveTradeJson is { } json ? JsonSerializer.Deserialize<TradeOffer>(json) : null,
            entity.WinnerId,
            entity.Version,
            entity.Sequence,
            [.. entity.Players.OrderBy(p => p.SeatOrder).Select(ToPlayer)],
            [.. entity.Spectators.Select(s => new Spectator(s.UserId))]);
 
        return Game.Restore(data, board, ToDecks(factory, entity.Cards));
    }
 
    // Prepisuje stanje partije u entitet (nov ili učitan iz baze).
    public void UpdateEntity(Game game, GameEntity entity)
    {
        entity.Id = game.Id;
        entity.Status = game.Status.ToString();
        entity.TurnPhase = game.TurnState.GetType().Name;
        entity.BoardType = game.Board.Type;
        entity.MaxPlayers = game.MaxPlayers;
        entity.StartCash = game.StartCash;
        entity.CurrentPlayerIndex = game.CurrentPlayerIndex;
        entity.LastRoll = game.LastRoll;
        entity.DoublesCount = game.DoublesCount;
        entity.DebtAmount = game.PendingDebt?.Amount;
        entity.DebtCreditorId = game.PendingDebt?.CreditorId;
        entity.ActiveTradeJson = game.ActiveTrade is null ? null : JsonSerializer.Serialize(game.ActiveTrade);
        entity.WinnerId = game.WinnerId;
        entity.Version = game.Version;
        entity.Sequence = game.Sequence;
 
        UpdatePlayers(game, entity);
        UpdateSpectators(game, entity);
        UpdateProperties(game, entity);
        UpdateCards(game, entity);
    }
 
    public MoveEntity ToEntity(GameEvent gameEvent) => new()
    {
        GameId = gameEvent.GameId,
        Sequence = gameEvent.Sequence,
        Type = gameEvent.Type,
        PlayerId = gameEvent.PlayerId,
        PayloadJson = gameEvent.Payload is null ? null : JsonSerializer.Serialize(gameEvent.Payload),
        CreatedAt = DateTime.UtcNow
    };
 
    private static void UpdatePlayers(Game game, GameEntity entity)
    {
        entity.Players.RemoveAll(row => game.Players.All(p => p.UserId != row.UserId));
 
        for (var i = 0; i < game.Players.Count; i++)
        {
            var player = game.Players[i];
            var row = entity.Players.FirstOrDefault(r => r.UserId == player.UserId);
            if (row is null)
            {
                row = new GamePlayerEntity { GameId = game.Id, UserId = player.UserId };
                entity.Players.Add(row);
            }
 
            row.SeatOrder = i;
            row.Cash = player.Cash;
            row.Position = player.Position;
            row.InJail = player.InJail;
            row.JailTurns = player.JailTurns;
            row.JailCards = player.JailCards;
            row.IsBankrupt = player.IsBankrupt;
            row.IsAway = player.IsAway;
        }
    }
 
    private static void UpdateSpectators(Game game, GameEntity entity)
    {
        entity.Spectators.RemoveAll(row => game.Spectators.All(s => s.UserId != row.UserId));
 
        foreach (var spectator in game.Spectators)
            if (entity.Spectators.All(row => row.UserId != spectator.UserId))
                entity.Spectators.Add(new GameSpectatorEntity { GameId = game.Id, UserId = spectator.UserId });
    }
 
    private static void UpdateProperties(Game game, GameEntity entity)
    {
        foreach (var space in game.Board.Spaces.OfType<OwnableSpace>())
        {
            var row = entity.Properties.FirstOrDefault(r => r.SpaceIndex == space.Index);
            if (row is null)
            {
                row = new PropertyStateEntity { GameId = game.Id, SpaceIndex = space.Index };
                entity.Properties.Add(row);
            }
 
            row.OwnerId = space.OwnerId;
            row.IsMortgaged = space.IsMortgaged;
            row.Houses = space is PropertySpace street ? street.Houses : 0;
        }
    }
 
    private static void UpdateCards(Game game, GameEntity entity)
    {
        foreach (var deck in game.Decks)
        {
            var order = 0;
            foreach (var card in deck.Cards)
            {
                var row = entity.Cards.FirstOrDefault(r => r.CardCode == card.Code);
                if (row is null)
                {
                    row = new GameCardEntity { GameId = game.Id, CardCode = card.Code, DeckType = deck.DeckType.ToString() };
                    entity.Cards.Add(row);
                }
 
                row.OrderIndex = order++;
            }
        }
    }
 
    private static Player ToPlayer(GamePlayerEntity row) =>
        Player.Restore(row.UserId, row.Cash, row.Position, row.InJail,
            row.JailTurns, row.JailCards, row.IsBankrupt, row.IsAway);
 
    // Fabrika pravi karte, a iz baze uzimamo samo njihov redosled.
    private static IReadOnlyList<CardDeck> ToDecks(IBoardFactory factory, List<GameCardEntity> rows)
    {
        var order = rows.ToDictionary(r => r.CardCode, r => r.OrderIndex);
        return [.. factory.CreateDecks()
            .Select(deck => new CardDeck(deck.DeckType, deck.Cards.OrderBy(c => order[c.Code])))];
    }
 
    private static ITurnState ToTurnState(string name) => name switch
    {
        nameof(WaitingForStart) => new WaitingForStart(),
        nameof(AwaitingRoll) => new AwaitingRoll(),
        nameof(AwaitingDecision) => new AwaitingDecision(),
        nameof(PayingDebt) => new PayingDebt(),
        nameof(InJailState) => new InJailState(),
        nameof(TurnFinished) => new TurnFinished(),
        nameof(GameOver) => new GameOver(),
        _ => throw new InvalidOperationException($"Nepoznata faza poteza: {name}")
    };
}
 