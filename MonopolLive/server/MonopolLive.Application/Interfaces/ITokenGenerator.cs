using MonopolLive.Domain.Users;

namespace MonopolLive.Application.Interfaces;

public interface ITokenGenerator
{
    string Create(User user);
}