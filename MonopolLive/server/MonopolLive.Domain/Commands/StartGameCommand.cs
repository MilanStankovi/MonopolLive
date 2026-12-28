using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public class StartGameCommand(Guid playerId) : GameCommand(playerId)
{
    internal override void Execute(Game game)
    {
        if (game.Players[0].UserId != PlayerId)
            throw new DomainException("Samo domaćin može da pokrene partiju.");

        game.Start();
    }
}