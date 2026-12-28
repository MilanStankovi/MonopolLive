using MonopolLive.Domain.Boards;

namespace MonopolLive.Domain.Games;

public record TradeOffer(
    Guid Id,
    Guid FromPlayer,
    Guid ToPlayer,
    int OfferedCash,
    IReadOnlyList<int> OfferedSpaces,
    int RequestedCash,
    IReadOnlyList<int> RequestedSpaces)
{
    internal void Validate(Game game)
    {
        if (FromPlayer == ToPlayer)
            throw new DomainException("Ne možeš da trguješ sam sa sobom.");
        if (OfferedCash == 0 && RequestedCash == 0 && OfferedSpaces.Count == 0 && RequestedSpaces.Count == 0)
            throw new DomainException("Ponuda je prazna.");

        ValidateSide(game, FromPlayer, OfferedCash, OfferedSpaces);
        ValidateSide(game, ToPlayer, RequestedCash, RequestedSpaces);
    }

    internal void Apply(Game game)
    {
        var from = game.GetPlayer(FromPlayer);
        var to = game.GetPlayer(ToPlayer);

        from.Pay(OfferedCash);
        to.Receive(OfferedCash);
        to.Pay(RequestedCash);
        from.Receive(RequestedCash);

        foreach (var index in OfferedSpaces)
            game.GetOwnable(index).TransferTo(ToPlayer);
        foreach (var index in RequestedSpaces)
            game.GetOwnable(index).TransferTo(FromPlayer);
    }

    private static void ValidateSide(Game game, Guid playerId, int cash, IReadOnlyList<int> spaces)
    {
        var player = game.GetPlayer(playerId);
        if (player.IsBankrupt || player.IsAway)
            throw new DomainException("Igrač trenutno ne može da trguje.");
        if (cash < 0 || cash > player.Cash)
            throw new DomainException("Igrač nema toliko novca.");

        foreach (var index in spaces)
        {
            var space = game.GetOwnable(index);
            if (space.OwnerId != playerId)
                throw new DomainException("Polje ne pripada igraču iz ponude.");
            if (space is PropertySpace street && game.Board.GetGroup(street.ColorGroup).Any(s => s.Houses > 0))
                throw new DomainException("Prvo prodaj kuće na ulicama ove boje.");
        }
    }
}