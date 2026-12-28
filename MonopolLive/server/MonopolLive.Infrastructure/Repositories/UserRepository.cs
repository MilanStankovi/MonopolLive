using Microsoft.EntityFrameworkCore;
using MonopolLive.Domain.Repositories;
using MonopolLive.Domain.Users;
using MonopolLive.Infrastructure.Entities;
using MonopolLive.Infrastructure.Persistence;
 
namespace MonopolLive.Infrastructure.Repositories;
 
public class UserRepository(MonopolDbContext context) : IUserRepository
{
    public async Task<User?> GetByNameAsync(string userName)
    {
        var entity = await context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        return entity is null
            ? null
            : new User(entity.Id, entity.UserName, entity.Email, entity.PasswordHash);
    }
 
    public Task<bool> ExistsAsync(string userName, string email) =>
        context.Users.AnyAsync(u => u.UserName == userName || u.Email == email);
 
    public async Task<IReadOnlyDictionary<Guid, string>> GetNamesAsync(IEnumerable<Guid> ids) =>
        await context.Users
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.UserName);
 
    public async Task AddAsync(User user)
    {
        context.Users.Add(new UserEntity
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            PasswordHash = user.PasswordHash
        });
        await context.SaveChangesAsync();
    }
}
 