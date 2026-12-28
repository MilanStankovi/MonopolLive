using MonopolLive.Domain.States;

namespace MonopolLive.Domain.Games;

public record GameData(
    Guid Id,
    GameStatus Status,
    int MaxPlayers,
    int StartCash,
    int CurrentPlayerIndex,
    ITurnState TurnState,
    int LastRoll,
    int DoublesCount,
    Debt? PendingDebt,
    TradeOffer? ActiveTrade,
    Guid? WinnerId,
    long Version,
    long Sequence,
    IReadOnlyList<Player> Players,
    IReadOnlyList<Spectator> Spectators);