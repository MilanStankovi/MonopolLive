using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class RailroadSpace(int index, string name, int price) : OwnableSpace(index, name, price)
{
    private static readonly int[] Rents = [25, 50, 100, 200];

    public override int CalculateRent(Game game) =>
        Rents[game.Board.CountOwned<RailroadSpace>(OwnerId) - 1];
}