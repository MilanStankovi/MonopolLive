using MonopolLive.Domain.Users;

namespace MonopolLive.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByNameAsync(string userName);
    Task AddAsync(User user);

    Task<bool> ExistsAsync(string userName, string email);
    Task<IReadOnlyDictionary<Guid, string>> GetNamesAsync(IEnumerable<Guid> ids);
}