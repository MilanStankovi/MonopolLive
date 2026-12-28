using MonopolLive.Application.Interfaces;
using MonopolLive.Domain;
using MonopolLive.Domain.Repositories;
using MonopolLive.Domain.Users;

namespace MonopolLive.Application.Services;

public class AuthService(IUserRepository users, ITokenGenerator tokens)
{
    public async Task RegisterAsync(string userName, string email, string password)
    {
        if (await users.ExistsAsync(userName, email))
            throw new DomainException("Korisničko ime ili email je zauzet.");

        await users.AddAsync(new User(Guid.NewGuid(), userName, email, PasswordHasher.Hash(password)));
    }

    
    public async Task<string?> LoginAsync(string userName, string password)
    {
        var user = await users.GetByNameAsync(userName);
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
            return null;

        return tokens.Create(user);
    }
}