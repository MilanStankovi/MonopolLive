using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class RollDiceCommand(Guid playerId) : GameCommand(playerId)
{
    internal override void Execute(Game game) =>
        game.PlayRoll(Random.Shared.Next(1, 7), Random.Shared.Next(1, 7));
}