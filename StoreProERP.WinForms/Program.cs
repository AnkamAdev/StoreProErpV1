using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StoreProERP.Data.Context;
using StoreProERP.Forms;
using StoreProERP.Forms.Master;
using StoreProERP.Services.Authentication;
using StoreProERP.Services.DependencyInjection;
using StoreProERP.Services.Interfaces;
using StoreProERP.Settings;
using StoreProERP.WinForms;

namespace StoreProERP;

internal static class Program
{
    public static IHost? AppHost { get; private set; }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        AppHost = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                var connectionString =
                    context.Configuration.GetConnectionString("DefaultConnection");

                services.AddDbContextFactory<ApplicationDbContext>(options =>
                    options.UseSqlServer(connectionString));

                services.AddStoreProServices();
                services.AddStoreProForms();
                services.AddSingleton<UserSettingsService>();                

            })
            .Build();

        using (var scope = AppHost.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();

            seeder.SeedAsync().GetAwaiter().GetResult();
        }

        using var scopeApp = AppHost.Services.CreateScope();

        var loginForm =
            scopeApp.ServiceProvider.GetRequiredService<LoginForm>();

        Application.Run(loginForm);
    }
}