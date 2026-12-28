using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class InJailState : ITurnState
{
    public bool Allows(GameCommand command) =>
        command is RollDiceCommand or PayBailCommand or UseJailCardCommand;
}