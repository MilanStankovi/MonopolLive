using System.Security.Claims;

namespace MonopolLive.Presentation.Security;

public static class UserExtensions
{
    
    public static Guid GetId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
}