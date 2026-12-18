using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Yadino.Application.Common.Abstractions;
using Yadino.Application.Common.Interfaces;

namespace Yadino.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        RegisterOpenGenericHandlers(
            services,
            assembly,
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>));

        return services;
    }

    private static void RegisterOpenGenericHandlers(
        IServiceCollection services,
        Assembly assembly,
        params Type[] handlerInterfaceTypes)
    {
        var openGenericSet = handlerInterfaceTypes.ToHashSet();

        var concreteClasses = assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false });

        foreach (var implementation in concreteClasses)
        {
            var matchingInterfaces = implementation
                .GetInterfaces()
                .Where(i => i.IsGenericType && openGenericSet.Contains(i.GetGenericTypeDefinition()));

            foreach (var serviceInterface in matchingInterfaces)
            {
                services.AddScoped(serviceInterface, implementation);
            }
        }
    }
}