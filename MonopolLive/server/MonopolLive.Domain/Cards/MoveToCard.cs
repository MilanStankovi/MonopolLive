using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Cards;

public class MoveToCard(string code, string text, int target) : Card(code, text)
{
    public override void Apply(Player player, Game game) => game.MoveTo(player, target);
}