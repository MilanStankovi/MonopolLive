using Microsoft.EntityFrameworkCore;
using MonopolLive.Domain.Events;
using MonopolLive.Domain.Games;
using MonopolLive.Domain.Repositories;
using MonopolLive.Infrastructure.Entities;
using MonopolLive.Infrastructure.Mapping;
using MonopolLive.Infrastructure.Persistence;
 
namespace MonopolLive.Infrastructure.Repositories;
 
public class GameRepository(MonopolDbContext context, GameMapper mapper) : IGameRepository
{
    public async Task<Game?> GetAsync(Guid id)
    {
        var entity = await GamesWithDetails().FirstOrDefaultAsync(g => g.Id == id);
        return entity is null ? null : mapper.ToDomain(entity);
    }
 
    public async Task<IReadOnlyList<Game>> ListActiveAsync()
    {
        var finished = GameStatus.Finished.ToString();
        var entities = await GamesWithDetails()
            .AsNoTracking()
            .Where(g => g.Status != finished && g.Players.Count > 0)
            .ToListAsync();
 
        return [.. entities.Select(mapper.ToDomain)];
    }
 
    public async Task AddAsync(Game game)
    {
        var entity = new GameEntity();
        mapper.UpdateEntity(game, entity);
        context.Games.Add(entity);
        await context.SaveChangesAsync();
    }
 
    
    public async Task SaveAsync(Game game, IReadOnlyList<GameEvent> events)
    {
        var entity = context.Games.Local.First(g => g.Id == game.Id);
        mapper.UpdateEntity(game, entity);
        context.Moves.AddRange(events.Select(mapper.ToEntity));
        await context.SaveChangesAsync();
    }
 
    private IQueryable<GameEntity> GamesWithDetails() =>
        context.Games
            .Include(g => g.Players)
            .Include(g => g.Spectators)
            .Include(g => g.Properties)
            .Include(g => g.Cards)
            .AsSplitQuery();
}
 