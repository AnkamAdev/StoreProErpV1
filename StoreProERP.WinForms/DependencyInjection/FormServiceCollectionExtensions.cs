using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Forms;

public static class FormServiceCollectionExtensions
{
    public static IServiceCollection AddStoreProForms(
        this IServiceCollection services)
    {
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();

        return services;
    }
}