using Microsoft.AspNetCore.SignalR;
using MonopolLive.Domain;
 
namespace MonopolLive.Presentation.Hubs;
 
// Prekršeno pravilo igre šalje klijentu kao poruku. Ostale greške SignalR sakriva.
public class DomainExceptionFilter : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext context, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        try
        {
            return await next(context);
        }
        catch (DomainException exception)
        {
            throw new HubException(exception.Message);
        }
    }
}
 