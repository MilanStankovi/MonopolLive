using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class TaxSpace(int index, string name, int amount) : Space(index, name)
{
    public int Amount { get; } = amount;

    public override void OnLand(Player player, Game game)
    {
                game.Charge(player, Amount, null);
    }
}