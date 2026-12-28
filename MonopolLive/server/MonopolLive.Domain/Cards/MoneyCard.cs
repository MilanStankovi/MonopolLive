using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Cards;

public class MoneyCard(string code, string text, int amount) : Card(code, text)
{
    public override void Apply(Player player, Game game)
    {
        if (amount >= 0)
            player.Receive(amount);
        else
            game.Charge(player, -amount, null);
    }
}