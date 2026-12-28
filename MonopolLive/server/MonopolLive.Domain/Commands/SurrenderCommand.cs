using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class SurrenderCommand(Guid playerId) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.Surrender(PlayerId);
}