using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class RespondToTradeCommand(Guid playerId, Guid tradeId, bool accept) : GameCommand(playerId)
{
    internal override bool AllowedOutOfTurn => true;

    internal override void Execute(Game game) => game.RespondToTrade(PlayerId, tradeId, accept);
}