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
    public partial class App : Application
    {
        public static IHost? AppHost { get; private set; }

        public App()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(AppContext.BaseDirectory);

                    config.AddJsonFile(
                        "appsettings.json",
                        optional: false,
                        reloadOnChange: true
                    );
                })
                .ConfigureServices((context, services) =>
                {
                    // 1. Configuration MySQL
                    var connectionString = context.Configuration
                        .GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException(
                            "Chaîne de connexion manquante.");

                    services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseMySql( connectionString,ServerVersion.AutoDetect(connectionString));
                    });

                    // 2. Protection des données Identity
                    // Corrige l'erreur IDataProtectionProvider
                    services.AddDataProtection();

                    // 3. Configuration ASP.NET Core Identity
                    services.AddIdentityCore<User>(options =>
                    {
                        // Règles de mot de passe
                        options.Password.RequireDigit = true;
                        options.Password.RequireLowercase = true;
                        options.Password.RequireUppercase = true;
                        options.Password.RequireNonAlphanumeric = true;
                        options.Password.RequiredLength = 8;

                        // Adresse courriel unique
                        options.User.RequireUniqueEmail = true;

                        // Verrouillage après plusieurs échecs
                        options.Lockout.DefaultLockoutTimeSpan =
                            TimeSpan.FromMinutes(5);

                        options.Lockout.MaxFailedAccessAttempts = 5;

                        options.Lockout.AllowedForNewUsers = true;
                    })
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

                    // 4. Service d'authentification
                    services.AddScoped<AuthService>();

                    // 4b. Session de l'utilisateur connecté (requis par MainVM)
                    services.AddSingleton<UserSession>();

                    // 5. Fenêtre principale
                    services.AddTransient<MainWindow>();

                    // 6. ViewModels
                    services.AddTransient<MainVM>();

                    services.AddTransient<IDisctrictService, DisctrictService>();
                    services.AddTransient<ITicketUrgencyService, TicketUrgencyService>();
                    services.AddTransient<ITicketService, TicketService>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Démarrer les services (une seule fois)
                await AppHost!.StartAsync();

                // Une portée gardée pour toute la vie de l'application (services Scoped)
                var scope = AppHost.Services.CreateScope();
                _applicationScope = scope;

                // Résoudre MainWindow avec ses dépendances et l'afficher (une seule fois)
                var mainWindow = scope.ServiceProvider.GetRequiredService<MainWindow>();
                MainWindow = mainWindow;
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur au démarrage : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                Shutdown();
            }
        }

      
       private IServiceScope? _applicationScope;

        protected override async void OnExit(ExitEventArgs e)
        {
            _applicationScope?.Dispose();

            if (AppHost != null)
            {
                await AppHost.StopAsync();
                AppHost.Dispose();
            }

            base.OnExit(e);
        }
    }
}