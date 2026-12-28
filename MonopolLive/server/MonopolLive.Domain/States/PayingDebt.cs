using MonopolLive.Domain.Commands;

namespace MonopolLive.Domain.States;

public class PayingDebt : ITurnState
{
    public bool Allows(GameCommand command) => command is MortgageCommand or SellHouseCommand;
}