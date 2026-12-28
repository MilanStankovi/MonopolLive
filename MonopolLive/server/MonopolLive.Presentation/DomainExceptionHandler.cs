using Microsoft.AspNetCore.Diagnostics;
using MonopolLive.Domain;

namespace MonopolLive.Presentation;


public class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DomainException)
            return false;

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { message = exception.Message }, cancellationToken);
        return true;
    }
}