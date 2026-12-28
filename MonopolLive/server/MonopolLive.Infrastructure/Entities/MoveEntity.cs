namespace MonopolLive.Infrastructure.Entities;

public class MoveEntity
{
    public long Id { get; set; }
    public Guid GameId { get; set; }
    public long Sequence { get; set; }
    public string Type { get; set; } = "";
    public Guid PlayerId { get; set; }
    public string? PayloadJson { get; set; }
    public DateTime CreatedAt { get; set; }
}