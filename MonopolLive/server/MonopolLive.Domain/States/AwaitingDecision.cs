using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class AwaitingDecision : ITurnState
{
    public bool Allows(GameCommand command) => command is BuyPropertyCommand or EndTurnCommand or MortgageCommand or SellHouseCommand;
}