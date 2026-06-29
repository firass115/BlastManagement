using BlastManagement.Api.Contracts.Responses;
using BlastManagement.Domain.Exceptions;
using BlastManagement.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace BlastManagement.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An unhandled exception occurred.");

        var response = exception switch
        {
            KeyNotFoundException ex => new ErrorResponse(
                ex.Message,
                "NOT_FOUND",
                StatusCodes.Status404NotFound),

            DomainException ex => new ErrorResponse(
                ex.Message,
                "DOMAIN_ERROR",
                StatusCodes.Status400BadRequest),

            ArgumentException ex => new ErrorResponse(
                ex.Message,
                "INVALID_ARGUMENT",
                StatusCodes.Status400BadRequest),

            ConcurrencyException ex => new ErrorResponse(
                ex.Message,
                "CONCURRENCY_ERROR",
                StatusCodes.Status409Conflict),

            _ => new ErrorResponse(
                "An internal error occurred.",
                "INTERNAL_SERVER_ERROR",
                StatusCodes.Status500InternalServerError)
        };

        httpContext.Response.StatusCode = response.StatusCode;
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}