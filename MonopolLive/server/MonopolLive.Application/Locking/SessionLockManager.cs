using System.Collections.Concurrent;

namespace MonopolLive.Application.Locking;

// Svaka partija ima svoju bravu, pa partije ne čekaju jedna drugu.
public class SessionLockManager
{
    private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();

    public async Task<IDisposable> LockAsync(Guid gameId)
    {
        var gameLock = _locks.GetOrAdd(gameId, _ => new SemaphoreSlim(1, 1));
        await gameLock.WaitAsync();
        return new Releaser(gameLock);
    }

    private sealed class Releaser(SemaphoreSlim gameLock) : IDisposable
    {
        public void Dispose() => gameLock.Release();
    }
}