using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class ReturnToGameCommand(Guid playerId) : GameCommand(playerId)
{
    internal override bool AllowedOutOfTurn => true;

    internal override void Execute(Game game) => game.Return(PlayerId);
}