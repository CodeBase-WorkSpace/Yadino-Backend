namespace Yadino.Api.ExceptionHandlers;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Yadino.Application.Common.Exceptions;
using Yadino.Domain.Common.Exceptions;

internal sealed class KnownExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<KnownExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails? problemDetails = exception switch
        {
            ApplicationValidationException validationEx => new ValidationProblemDetails(
                new Dictionary<string, string[]>(validationEx.Errors))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Failed",
                Detail = validationEx.Message,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1"
            },

            DomainException domainEx => new ProblemDetails
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "Domain Rule Violation",
                Detail = domainEx.Message,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.21",
                Extensions = { ["errorCode"] = domainEx.Code }
            },

            NotFoundException notFoundEx => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Resource Not Found",
                Detail = notFoundEx.Message,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5"
            },

            ConflictException conflictEx => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Resource Conflict",
                Detail = conflictEx.Message,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10"
            },

            _ => null
        };

        if (problemDetails is null)
        {
            return false;
        }

        logger.LogWarning(
            exception,
            "Handled known exception {ExceptionType}: {Message}",
            exception.GetType().Name,
            exception.Message);

        httpContext.Response.StatusCode = problemDetails.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        });
    }
}