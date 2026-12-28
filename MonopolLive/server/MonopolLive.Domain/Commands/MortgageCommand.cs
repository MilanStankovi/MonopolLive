using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class MortgageCommand(Guid playerId, int spaceIndex) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.Mortgage(spaceIndex);
}