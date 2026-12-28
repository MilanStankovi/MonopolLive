using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public interface ITurnState
{
    bool Allows(GameCommand command);
}