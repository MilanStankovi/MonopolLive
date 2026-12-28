using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class UseJailCardCommand(Guid playerId) : GameCommand(playerId)
{
    internal override void Execute(Game game) => game.UseJailCard();
}