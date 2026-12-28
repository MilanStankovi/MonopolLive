namespace MonopolLive.Infrastructure.Entities;

public class GamePlayerEntity
{
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public int SeatOrder { get; set; }
    public int Cash { get; set; }
    public int Position { get; set; }
    public bool InJail { get; set; }
    public int JailTurns { get; set; }
    public int JailCards { get; set; }
    public bool IsBankrupt { get; set; }
    public bool IsAway { get; set; }
}