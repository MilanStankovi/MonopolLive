namespace MonopolLive.Infrastructure.Entities;

public class GameCardEntity
{
    public Guid GameId { get; set; }
    public string CardCode { get; set; } = "";
    public string DeckType { get; set; } = "";
    public int OrderIndex { get; set; }
}