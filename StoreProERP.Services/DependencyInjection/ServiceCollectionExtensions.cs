using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Services.Authentication;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Initialization;

namespace StoreProERP.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStoreProServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        return services;
    }
}
