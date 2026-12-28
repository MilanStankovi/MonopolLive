namespace MonopolLive.Domain.Users;

public class User(Guid id, string userName, string email, string passwordHash)
{
    public Guid Id { get; } = id;
    public string UserName { get; } = userName;
    public string Email { get; } = email;
    public string PasswordHash { get; } = passwordHash;
}