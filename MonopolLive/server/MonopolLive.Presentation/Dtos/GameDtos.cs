namespace MonopolLive.Presentation.Dtos;

public record CreateGameDto(int MaxPlayers = 4, int StartCash = 1500, string BoardType = "Classic");

public record JoinGameDto(bool AsSpectator = false);

public record GameCreatedDto(Guid GameId);

public record TradeDto(
    Guid ToPlayer, int OfferedCash, int[] OfferedSpaces, int RequestedCash, int[] RequestedSpaces);