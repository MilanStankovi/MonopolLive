namespace MonopolLive.Infrastructure.Entities;

public class PropertyStateEntity
{
    public Guid GameId { get; set; }
    public int SpaceIndex { get; set; }
    public Guid? OwnerId { get; set; }
    public int Houses { get; set; }
    public bool IsMortgaged { get; set; }
}