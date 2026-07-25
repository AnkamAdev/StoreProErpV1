using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Services.Authentication;
using StoreProERP.Services.Categories;
using StoreProERP.Services.Initialization;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStoreProServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
