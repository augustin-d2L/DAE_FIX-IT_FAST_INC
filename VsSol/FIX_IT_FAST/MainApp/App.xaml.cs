using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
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
        //TODO: Traduire exceptions et chaines de caractères en backend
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
                        //Show exception when db fails (bad pwd or time out )
                        try
                        {
                            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Database connection failed.\nThe app will close after this message.\n\nDetails: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            Shutdown();
                        }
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
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

                    // 4. Services
                    services.AddScoped<AuthService>();
                    services.AddSingleton<INavigationService, NavigationService>();
                    services.AddTransient<IDisctrictService, DisctrictService>();
                    services.AddTransient<ITicketUrgencyService, TicketUrgencyService>();
                    services.AddTransient<ITicketService, TicketService>();
                    services.AddScoped<EmployeeService>();
                    services.AddTransient<IClientService, ClientService>();
                    services.AddTransient<ICompanyService, CompanyService>();

                    // Session
                    services.AddSingleton<UserSession>();

                    // 5. Fenêtre principale
                    services.AddTransient<MainWindow>();

                    // 6. ViewModels
                    services.AddTransient<LoginVM>();
                    services.AddTransient<DashboardVM>();
                    services.AddTransient<WorkspaceVM>();
                    services.AddTransient<CreateTicketVM>();
                    services.AddTransient<TicketDetailVM>();
                    services.AddTransient<CreateAccountVM>();
                    services.AddTransient<EmployeeVM>();
                    services.AddTransient<MainVM>();
                })
                .Build();
        }
        private static async Task InitializeRolesAsync(
    IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<User>>();

            // Créer les rôles manquants
            foreach (var role in new[]
            {
        "Admin",
        "ChefEquipe",
        "N1",
        "N2",
        "N3"
    })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            string.Join("; ",
                                result.Errors.Select(e => e.Description)));
                }
            }

            // Récupérer l'administrateur existant
            var admin = await userManager.FindByNameAsync("Admin");

            if (admin == null)
                throw new InvalidOperationException(
                    "Le compte administrateur initial est introuvable.");

            // Lui attribuer le rôle Admin
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var result = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ",
                            result.Errors.Select(e => e.Description)));
            }
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Démarrer les services (une seule fois)
                await AppHost!.StartAsync();

                //avoid "Page does not exist" exception
                var navigation = AppHost.Services.GetRequiredService<INavigationService>();
                navigation.AddPage<LoginVM>(Pages.Login);
                navigation.AddPage<DashboardVM>(Pages.Dashboard);
                navigation.AddPage<WorkspaceVM>(Pages.Workspace);
                navigation.AddPage<CreateTicketVM>(Pages.CreateTicket);
                navigation.AddPage<TicketDetailVM>(Pages.TicketDetail);
                navigation.AddPage<CreateAccountVM>(Pages.CreateAccount);
                navigation.AddPage<EmployeeVM>(Pages.Employees);

                // Une portée gardée pour toute la vie de l'application (services Scoped)
                var scope = AppHost.Services.CreateScope();
                _applicationScope = scope;
                await InitializeRolesAsync(scope.ServiceProvider);

                var sp = scope.ServiceProvider;
                var nav = sp.GetRequiredService<INavigationService>();

                nav.AddPage<LoginVM>(Pages.Login);
                nav.AddPage<DashboardVM>(Pages.Dashboard);
                nav.AddPage<CreateTicketVM>(Pages.CreateTicket);
                nav.AddPage<TicketDetailVM>(Pages.TicketDetail);
                nav.AddPage<CreateAccountVM>(Pages.CreateAccount);
                nav.AddPage<EmployeeVM>(Pages.Employees);

                // Résoudre MainWindow avec ses dépendances et l'afficher (une seule fois)
                var mainWindow = _applicationScope.ServiceProvider.GetRequiredService<MainWindow>();
                MainWindow = mainWindow;
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Startup error: {ex.Message}",
                    "Error",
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
