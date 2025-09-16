using Microsoft.Extensions.DependencyInjection;

namespace OrderSummary.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register mediators, validators, mappers, query handlers, etc.
        return services;
    }
}