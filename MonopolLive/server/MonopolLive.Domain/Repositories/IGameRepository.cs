using MonopolLive.Domain.Events;
using MonopolLive.Domain.Games;

namespace MonopolLive.Domain.Repositories;

public interface IGameRepository
{
    Task<Game?> GetAsync(Guid id);
    Task AddAsync(Game game);
    Task SaveAsync(Game game, IReadOnlyList<GameEvent> events);
    Task<IReadOnlyList<Game>> ListActiveAsync();
}