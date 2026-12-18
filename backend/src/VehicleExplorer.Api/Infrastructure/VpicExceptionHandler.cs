using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Api.Vpic;

namespace VehicleExplorer.Api.Infrastructure;

/// <summary>Turns a vPIC outage into a clean 502 ProblemDetails instead of a 500 stack trace.</summary>
public sealed class VpicExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not VpicUnavailableException)
        {
            return false;
        }

        context.Response.StatusCode = StatusCodes.Status502BadGateway;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status502BadGateway,
                Title = "Upstream service unavailable",
                Detail = exception.Message,
            },
        });
    }
}
