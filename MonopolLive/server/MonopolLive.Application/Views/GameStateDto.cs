namespace MonopolLive.Application.Views;
 
public record GameStateDto(
    Guid GameId,
    string Status,
    string BoardType,
    int MaxPlayers,
    int StartCash,
    bool IsPaused,
    string TurnPhase,
    Guid? CurrentPlayerId,
    int LastRoll,
    Guid? WinnerId,
    long Version,
    IReadOnlyList<PlayerDto> Players,
    IReadOnlyList<SpaceDto> Spaces);
 
public record PlayerDto(
    Guid UserId, string UserName, int Position, bool InJail, bool IsBankrupt, bool IsAway);
 
public record SpaceDto(
    int Index, string Name, string Kind, string? ColorGroup, int? Price,
    Guid? OwnerId, int Houses, bool IsMortgaged);
 
public record GameSummaryDto(
    Guid GameId, string HostName, int PlayerCount, int MaxPlayers, string Status);
 