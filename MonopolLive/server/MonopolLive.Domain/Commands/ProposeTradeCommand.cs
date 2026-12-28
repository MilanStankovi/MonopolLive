using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class ProposeTradeCommand(
    Guid playerId,
    Guid toPlayer,
    int offeredCash,
    IReadOnlyList<int> offeredSpaces,
    int requestedCash,
    IReadOnlyList<int> requestedSpaces) : GameCommand(playerId)
{
    internal override void Execute(Game game) =>
        game.ProposeTrade(new TradeOffer(Guid.NewGuid(), PlayerId, toPlayer,
            offeredCash, offeredSpaces, requestedCash, requestedSpaces));
}