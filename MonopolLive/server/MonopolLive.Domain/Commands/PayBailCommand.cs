using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class PayBailCommand(Guid playerId) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.PayBail();
}