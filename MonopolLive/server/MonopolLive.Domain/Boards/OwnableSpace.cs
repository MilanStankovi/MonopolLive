using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Boards;

public abstract class OwnableSpace(int index, string name, int price) : Space(index, name)
{
    public int Price { get; } = price;
    public Guid? OwnerId { get; private set; }
    public bool IsMortgaged { get; private set; }
    public int MortgageValue => Price / 2;
    public int UnmortgageCost => (MortgageValue * 11 + 9) / 10;

    public abstract int CalculateRent(Game game);

    public void Buy(Player player)
    {
        if (OwnerId is not null)
            throw new DomainException("Polje već ima vlasnika.");

        player.Pay(Price);
        OwnerId = player.UserId;
    }

        public virtual void Mortgage(Player player)
    {
        EnsureOwner(player);
        if (IsMortgaged)
            throw new DomainException("Polje je već pod hipotekom.");

        IsMortgaged = true;
        player.Receive(MortgageValue);
    }

    public void Unmortgage(Player player)
    {
        EnsureOwner(player);
        if (!IsMortgaged)
            throw new DomainException("Polje nije pod hipotekom.");

        player.Pay(UnmortgageCost);
        IsMortgaged = false;
    }

    public void TransferTo(Guid? newOwnerId)
    {
        OwnerId = newOwnerId;
        if (newOwnerId is null)
            IsMortgaged = false;
    }

    public void Restore(Guid? ownerId, bool isMortgaged)
    {
        OwnerId = ownerId;
        IsMortgaged = isMortgaged;
    }

    public override void OnLand(Player player, Game game)
    {
        if (OwnerId is null || OwnerId == player.UserId || IsMortgaged)
            return;

        game.Charge(player, CalculateRent(game), OwnerId);
    }

    protected void EnsureOwner(Player player)
    {
        if (OwnerId != player.UserId)
            throw new DomainException("Polje nije tvoje.");
    }
}