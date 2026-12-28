using System.Collections.Concurrent;
using MonopolLive.Application.Services;
using MonopolLive.Domain;
 
namespace MonopolLive.Presentation.Hubs;
 
// Pamti ko trenutno gleda koju partiju. Ko se ne vrati za 30 sekundi, izlazi iz nje.
public class ConnectionTracker(IServiceScopeFactory scopes, ILogger<ConnectionTracker> logger)
{
    private static readonly TimeSpan ReturnTime = TimeSpan.FromSeconds(30);
 
    private readonly ConcurrentDictionary<string, (Guid UserId, Guid GameId)> _connections = new();
 
    public void Add(string connectionId, Guid userId, Guid gameId) =>
        _connections[connectionId] = (userId, gameId);
 
    public void Remove(string connectionId)
    {
        // Ne čekamo da prođe 30 sekundi, provera se nastavlja u pozadini.
        if (_connections.TryRemove(connectionId, out var member))
            _ = LeaveIfNotBackAsync(member);
    }
 
    private async Task LeaveIfNotBackAsync((Guid UserId, Guid GameId) member)
    {
        await Task.Delay(ReturnTime);
        if (_connections.Values.Contains(member))
            return;
 
        try
        {
            using var scope = scopes.CreateScope();
            var games = scope.ServiceProvider.GetRequiredService<GameService>();
            await games.LeaveAsync(member.UserId, member.GameId);
        }
        catch (DomainException)
        {
            // Već je izašao, ispao je ili je partija završena.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Igrač nije označen kao odsutan.");
        }
    }
}
 