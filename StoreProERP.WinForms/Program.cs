using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StoreProERP.Data.Context;
using StoreProERP.Forms;
using StoreProERP.Forms.Master;
using StoreProERP.Infrastructure.Configuration;
using StoreProERP.Infrastructure.Database;
using StoreProERP.Infrastructure.Logging;
using StoreProERP.Services.Authentication;
using StoreProERP.Services.DependencyInjection;
using StoreProERP.Services.Interfaces;
using StoreProERP.Settings;
using StoreProERP.WinForms;
using System;
using System.Threading;
using System.Windows.Forms;

namespace StoreProERP;

internal static class Program
{
    public static IHost? AppHost { get; private set; }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Configure exception handling FIRST
        Application.SetUnhandledExceptionMode(
            UnhandledExceptionMode.CatchException);

        Application.ThreadException += Application_ThreadException;

        AppDomain.CurrentDomain.UnhandledException +=
            CurrentDomain_UnhandledException;

        // Build Host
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
                services.AddSingleton<DatabaseSettingsService>();
                services.AddSingleton<DatabaseMaintenanceService>();

            })
            .Build();

    //    var db =
    //Program.AppHost!
    //    .Services
    //    .GetRequiredService<DatabaseSettingsService>();

    //    var builder = db.Load();

    //    MessageBox.Show(builder.InitialCatalog);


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



    private static void Application_ThreadException(
        object? sender,
        ThreadExceptionEventArgs e)
    {
        FileLogger.Log(e.Exception);

        MessageBox.Show(
            "An unexpected error occurred.\n\n" +
            "A log file has been created.\n\n" +
            e.Exception.Message,
            "StorePro ERP",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void CurrentDomain_UnhandledException(
    object? sender,
    UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            FileLogger.Log(ex);

            MessageBox.Show(
                "A fatal application error occurred.\n\n" +
                "A log file has been created.\n\n" +
                ex.Message,
                "StorePro ERP",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}