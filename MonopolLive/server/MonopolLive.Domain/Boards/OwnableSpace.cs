using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public abstract class OwnableSpace(int index, string name, int price) : Space(index, name)
{
    public int Price { get; } = price;
    public Guid? OwnerId { get; private set; }
    public bool IsMortgaged { get; private set; }

    public abstract int CalculateRent(Game game);

    public void Buy(Player player)
    {
        if (OwnerId is not null)
            throw new DomainException("Polje već ima vlasnika.");

        player.Pay(Price);
        OwnerId = player.UserId;
    }

    public override void OnLand(Player player, Game game)
    {
        if (OwnerId is null || OwnerId == player.UserId || IsMortgaged)
            return;

        var rent = CalculateRent(game);
        player.Pay(rent);
        game.GetPlayer(OwnerId.Value).Receive(rent);
    }
}