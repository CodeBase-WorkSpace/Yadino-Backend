using System.Diagnostics;
using FastEndpoints;
using FastEndpoints.Swagger;
using Yadino.Api.ExceptionHandlers;

namespace Yadino.Api.Extensions;

public static class PresentationExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance =
                    $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                context.ProblemDetails.Extensions["traceId"] =
                    Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            };
        });

        services.AddExceptionHandler<KnownExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services
            .AddFastEndpoints()
            .SwaggerDocument(options =>
            {
                options.MaxEndpointVersion = 1;
                options.DocumentSettings = settings =>
                {
                    settings.Title = "Yadino API";
                    settings.Version = "v1";
                    settings.DocumentName = "v1";
                };
            });

        return services;
    }
}