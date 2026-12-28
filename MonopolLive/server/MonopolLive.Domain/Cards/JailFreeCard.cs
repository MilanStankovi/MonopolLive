using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Cards;

public class JailFreeCard(string code, string text) : Card(code, text)
{
    public override void Apply(Player player, Game game) => player.AddJailCard();
}