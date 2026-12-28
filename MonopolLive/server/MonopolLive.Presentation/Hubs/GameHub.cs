using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MonopolLive.Application.Services;
using MonopolLive.Domain;
using MonopolLive.Domain.Commands;
using MonopolLive.Presentation.Dtos;
using MonopolLive.Presentation.Security;
 
namespace MonopolLive.Presentation.Hubs;
 
// Prima poteze igrača. Šta se desilo, klijenti saznaju preko RabbitMQ-a.
[Authorize]
public class GameHub(GameService games, ConnectionTracker connections) : Hub
{
    private Guid UserId => Context.User!.GetId();
 
    // Klijent je otvorio tablu. Ako je igrač bio odsutan, vraća se u partiju.
    public async Task Enter(Guid gameId)
    {
        if (!await games.IsMemberAsync(UserId, gameId))
            throw new DomainException("Nisi u ovoj partiji.");
 
        connections.Add(Context.ConnectionId, UserId, gameId);
        await games.JoinAsync(UserId, gameId, asSpectator: true);
    }
 
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        connections.Remove(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
 
    public Task StartGame(Guid gameId) => games.ExecuteAsync(gameId, new StartGameCommand(UserId));
 
    public Task RollDice(Guid gameId) => games.ExecuteAsync(gameId, new RollDiceCommand(UserId));
 
    public Task BuyProperty(Guid gameId) => games.ExecuteAsync(gameId, new BuyPropertyCommand(UserId));
 
    public Task EndTurn(Guid gameId) => games.ExecuteAsync(gameId, new EndTurnCommand(UserId));
 
    public Task PayBail(Guid gameId) => games.ExecuteAsync(gameId, new PayBailCommand(UserId));
 
    public Task UseJailCard(Guid gameId) => games.ExecuteAsync(gameId, new UseJailCardCommand(UserId));
 
    public Task BuildHouse(Guid gameId, int spaceIndex) =>
        games.ExecuteAsync(gameId, new BuildHouseCommand(UserId, spaceIndex));
 
    public Task SellHouse(Guid gameId, int spaceIndex) =>
        games.ExecuteAsync(gameId, new SellHouseCommand(UserId, spaceIndex));
 
    public Task Mortgage(Guid gameId, int spaceIndex) =>
        games.ExecuteAsync(gameId, new MortgageCommand(UserId, spaceIndex));
 
    public Task Unmortgage(Guid gameId, int spaceIndex) =>
        games.ExecuteAsync(gameId, new UnmortgageCommand(UserId, spaceIndex));
 
    public Task ProposeTrade(Guid gameId, TradeDto trade) =>
        games.ExecuteAsync(gameId, new ProposeTradeCommand(UserId, trade.ToPlayer,
            trade.OfferedCash, trade.OfferedSpaces, trade.RequestedCash, trade.RequestedSpaces));
 
    public Task RespondToTrade(Guid gameId, Guid tradeId, bool accept) =>
        games.ExecuteAsync(gameId, new RespondToTradeCommand(UserId, tradeId, accept));
 
    public Task Surrender(Guid gameId) => games.ExecuteAsync(gameId, new SurrenderCommand(UserId));
}
 