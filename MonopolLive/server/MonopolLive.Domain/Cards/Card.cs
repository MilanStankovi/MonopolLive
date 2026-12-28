using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Cards;
public abstract class Card(string code, string text)
{
    public string Code { get; } = code;
    public string Text { get; } = text;

    public abstract void Apply(Player player, Game game);
}