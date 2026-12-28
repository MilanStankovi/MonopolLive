using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class AwaitingRoll : ITurnState
{
    public bool Allows(GameCommand command) => command is RollDiceCommand or MortgageCommand or UnmortgageCommand
    or BuildHouseCommand or SellHouseCommand  or ProposeTradeCommand;
}