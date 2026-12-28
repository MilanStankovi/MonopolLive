using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class GameOver : ITurnState
{
    public bool Allows(GameCommand command) => false;
}