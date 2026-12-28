using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Commands;

public abstract class GameCommand(Guid playerId)
{
    public Guid PlayerId { get; } = playerId;

    internal abstract void Execute(Game game);
}