using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class WaitingForStart : ITurnState
{
    public bool Allows(GameCommand command) => command is StartGameCommand;
}