using System.Diagnostics;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

namespace Yadino.Api.Extensions;

public static class MiddlewareExtensions
{
    public static WebApplication UsePresentation(this WebApplication app)
    {
      
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        
        app.UseFastEndpoints(config =>
        {
            config.Endpoints.RoutePrefix = "api";
            config.Versioning.Prefix = "v";
            config.Versioning.DefaultVersion = 1;
            config.Versioning.PrependToRoute = true;
            
            config.Errors.UseProblemDetails(x =>
            {
                x.AllowDuplicateErrors = false;
                x.IndicateErrorCode = true;
                x.ResponseBuilder = (failures, ctx, statusCode) =>
                {
                    var errors = failures
                        .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
                        .ToDictionary(g => g.Key, g => g.Distinct().ToArray());

                    return new ValidationProblemDetails(errors)
                    {
                        Status = statusCode,
                        Title = "Validation Failed",
                        Detail = "One or more API validation failures occurred.",
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                        Instance = $"{ctx.Request.Method} {ctx.Request.Path}",
                        Extensions = { ["traceId"] = Activity.Current?.Id ?? ctx.TraceIdentifier }
                    };
                };
            });
        });
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen(options =>
            {
                options.Path = "/openapi/{documentName}.json";
            });

            app.MapScalarApiReference(options =>
            {
                options
                    .WithTitle("Yadino API")
                    .WithTheme(ScalarTheme.Purple)
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            });
        }

        return app;
    }
}