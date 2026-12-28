using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public class PropertySpace(int index, string name, int price, string colorGroup, int housePrice, int[] rents)
    : OwnableSpace(index, name, price)
{
    public const int Hotel = 5;

    public string ColorGroup { get; } = colorGroup;
    public int HousePrice { get; } = housePrice;
    public int Houses { get; private set; }

    public int HouseSellPrice => HousePrice / 2;

    public override int CalculateRent(Game game)
    {
        if (Houses == 0 && game.Board.OwnsWholeGroup(OwnerId, ColorGroup))
            return rents[0] * 2;

        return rents[Houses];
    }

    public void Build(Player player, Board board)
    {
        EnsureOwner(player);
        var group = board.GetGroup(ColorGroup);

        if (!board.OwnsWholeGroup(player.UserId, ColorGroup))
            throw new DomainException("Moraš imati sve ulice ove boje.");
        if (group.Any(s => s.IsMortgaged))
            throw new DomainException("Nijedna ulica ove boje ne sme biti pod hipotekom.");
        if (Houses == Hotel)
            throw new DomainException("Na ulici je već hotel.");
        if (group.Any(s => s.Houses < Houses))
            throw new DomainException("Kuće se grade ravnomerno.");

        player.Pay(HousePrice);
        Houses++;
    }

    public void SellHouse(Player player, Board board)
    {
        EnsureOwner(player);
        if (Houses == 0)
            throw new DomainException("Na ulici nema kuća.");
        if (board.GetGroup(ColorGroup).Any(s => s.Houses > Houses))
            throw new DomainException("Kuće se prodaju ravnomerno.");

        Houses--;
        player.Receive(HouseSellPrice);
    }

    public void RestoreHouses(int houses) => Houses = houses;
    
    public int RemoveAllHouses()
    {
        var value = Houses * HouseSellPrice;
        Houses = 0;
        return value;
    }
}