using System.Text.Json.Serialization;
using MonopolLive.Domain.Games;
 
namespace MonopolLive.Application.Views;
 
[JsonPolymorphic(TypeDiscriminatorPropertyName = "role")]
[JsonDerivedType(typeof(HostViewDto), "host")]
[JsonDerivedType(typeof(PlayerViewDto), "player")]
[JsonDerivedType(typeof(SpectatorViewDto), "spectator")]
public abstract record GameViewDto(GameStateDto Game);
 
public record HostViewDto(GameStateDto Game, bool CanStart, IReadOnlyList<string> Spectators)
    : GameViewDto(Game);
 
public record PlayerViewDto(GameStateDto Game, int MyCash, int MyJailCards, Debt? MyDebt, TradeOffer? MyTrade)
    : GameViewDto(Game);
 
public record SpectatorViewDto(GameStateDto Game, IReadOnlyList<PlayerStatsDto> Statistics)
    : GameViewDto(Game);
 
public record PlayerStatsDto(Guid UserId, int Cash, int PropertyValue, int Houses);
 