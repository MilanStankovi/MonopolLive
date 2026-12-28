namespace MonopolLive.Infrastructure.Entities;

public class GameEntity
{
    public Guid Id { get; set; }
    public string Status { get; set; } = "";
    public string TurnPhase { get; set; } = "";
    public string BoardType { get; set; } = "";
    public int MaxPlayers { get; set; }
    public int StartCash { get; set; }
    public int CurrentPlayerIndex { get; set; }
    public int LastRoll { get; set; }
    public int DoublesCount { get; set; }
    public int? DebtAmount { get; set; }
    public Guid? DebtCreditorId { get; set; }
    public string? ActiveTradeJson { get; set; }
    public Guid? WinnerId { get; set; }
    public long Version { get; set; }
    public long Sequence { get; set; }

    public List<GamePlayerEntity> Players { get; set; } = [];
    public List<GameSpectatorEntity> Spectators { get; set; } = [];
    public List<PropertyStateEntity> Properties { get; set; } = [];
    public List<GameCardEntity> Cards { get; set; } = [];
}