using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application.Shared.Exceptions;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Web.Host.ExceptionHandling
{
    /// <summary>
    /// Maps known exceptions to ProblemDetails:
    /// broken business rule -> 400 with an error code, vPIC down -> 502.
    /// Anything else falls through to the default 500 handler.
    /// </summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = exception switch
            {
                BusinessException businessException => new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "The request is not valid.",
                    Detail = businessException.Message,
                    Extensions = { ["code"] = businessException.Code },
                },
                ExternalServiceUnavailableException externalException => new ProblemDetails
                {
                    Status = StatusCodes.Status502BadGateway,
                    Title = "Upstream service unavailable.",
                    Detail = externalException.Message,
                },
                _ => null,
            };

            if (problemDetails is null)
                return false;

            httpContext.Response.StatusCode = problemDetails.Status!.Value;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception,
            });
        }
    }
}
