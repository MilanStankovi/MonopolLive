using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class UnmortgageCommand(Guid playerId, int spaceIndex) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.Unmortgage(spaceIndex);
}