using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class SellHouseCommand(Guid playerId, int spaceIndex) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.SellHouse(spaceIndex);
}