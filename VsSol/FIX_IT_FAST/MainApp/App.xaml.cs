using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services;
using MainApp.ViewModels;
using MainApp.Views;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows;

namespace MainApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Expose the hosting container globally to resolve services if needed
        public static IHost? AppHost { get; private set; }

        public App()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    // Tells the host to look for appsettings.json where the executable runs
                    config.SetBasePath(AppContext.BaseDirectory);
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    // 1. Fetch your MySQL connection string from appsettings.json
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

                    // 2. Add your EF Core AppDbContext like a web API template
                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                    });

                    // 3. Register your UI windows (Views)
                    services.AddSingleton<MainWindow>();

                    // 4. Register your ViewModels (Replacing your old Controllers)
                    services.AddTransient<MainVM>();

                    services.AddTransient<IDisctrictService, DisctrictService>();
                    services.AddTransient<ITicketUrgencyService, TicketUrgencyService>();
                    services.AddTransient<ITicketService, TicketService>();
                })


                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            // Start the application hosting services background infrastructure
            await AppHost!.StartAsync();

           


            // Pull MainWindow out of the DI container with its dependencies already injected
            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            // Clean up resources cleanly upon closing the desktop window
            if (AppHost != null)
            {
                await AppHost.StopAsync();
                AppHost.Dispose();
            }
            base.OnExit(e);
        }
    }
}
