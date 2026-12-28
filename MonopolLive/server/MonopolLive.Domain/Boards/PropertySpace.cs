using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class PropertySpace(int index, string name, int price, string colorGroup, int housePrice, int[] rents)
    : OwnableSpace(index, name, price)
{
    public string ColorGroup { get; } = colorGroup;
    public int HousePrice { get; } = housePrice;
    public int Houses { get; private set; }

        public override int CalculateRent(Game game)
    {
        if (Houses == 0 && game.Board.OwnsWholeGroup(OwnerId, ColorGroup))
            return rents[0] * 2;

        return rents[Houses];
    }
}