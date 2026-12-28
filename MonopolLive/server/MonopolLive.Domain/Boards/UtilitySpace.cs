using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class UtilitySpace(int index, string name, int price) : OwnableSpace(index, name, price)
{
    public override int CalculateRent(Game game)
    {
        var multiplier = game.Board.CountOwned<UtilitySpace>(OwnerId) == 2 ? 10 : 4;
        return game.LastRoll * multiplier;
    }
}