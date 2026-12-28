using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class TurnFinished : ITurnState
{
    public bool Allows(GameCommand command) => command is EndTurnCommand or MortgageCommand or UnmortgageCommand
    or BuildHouseCommand or SellHouseCommand  or ProposeTradeCommand;
}