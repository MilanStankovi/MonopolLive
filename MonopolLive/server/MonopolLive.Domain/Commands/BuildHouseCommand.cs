using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class BuildHouseCommand(Guid playerId, int spaceIndex) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.BuildHouse(spaceIndex);
}