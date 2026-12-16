using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels;
using MainApp.ViewModels.components;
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
                    .AddRoles<Role>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

                    // 4. Services
                    services.AddSingleton<ITranslateService, TranslateService>();
                    services.AddScoped<AuthService>(); // todo remplacer par interface + service
                    services.AddSingleton<INavigationService, NavigationService>();
                    services.AddTransient<IDisctrictService, DisctrictService>();
                    services.AddTransient<ITicketUrgencyService, TicketUrgencyService>();
                    services.AddTransient<ITicketService, TicketService>();
                    services.AddTransient<ITicketImageService, TicketImageService>();       
                    services.AddScoped<EmployeeService>(); // todo supprimer
                    services.AddTransient<IClientService, ClientService>();
                    services.AddTransient<ICompanyService, CompanyService>();
                    services.AddTransient<ICommentService, CommentService>();
                    services.AddTransient<ICommentTypeService, CommentTypeService>();
                    services.AddTransient<ILinkedTicketService, LinkedTicketService>();
                    services.AddTransient<IStatsService, StatsService>();
                    services.AddTransient<IMessageSupportService, MessageSupportService>();

                    services.AddScoped<RoleService>();
                    services.AddTransient<IEmployeeService, EmployeeService>();

                    // Session
                    services.AddSingleton<UserSession>();

                    // 5. Fenêtre principale
                    services.AddTransient<MainWindow>();

                    // 6. ViewModels
                    services.AddTransient<LanguageToggleVM>();
                    services.AddTransient<ContactSupportButtonVM>();


                    services.AddTransient<LoginVM>();
                    services.AddTransient<WorkspaceVM>();
                    services.AddTransient<TeamDashboardVM>();
                    services.AddTransient<CreateTicketVM>();
                    services.AddTransient<TicketDetailVM>();
                    services.AddTransient<CreateEditAccountVM>();
                    services.AddTransient<EmployeeVM>();
                    services.AddTransient<MainVM>();
                    services.AddTransient<RolePermissionsVM>();
                    services.AddTransient<StatsVM>();
                    services.AddTransient<EmployeeStatsVM>();
                    services.AddTransient<WallboardVM>();
                    services.AddTransient<ClientsAndCompaniesVM>();
                    services.AddTransient<ClientFormVM>();
                    services.AddTransient<TicketUrgencyVM>();
                    services.AddTransient<CompanyFormVM>();
                    services.AddTransient<ContactSupportVM>();

                    services.AddTransient<TicketSupportDetailVM>();
                    services.AddTransient<TicketSupportVM>();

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

                //avoid "Page does not exist" exception
                var navigation = AppHost.Services.GetRequiredService<INavigationService>();
                navigation.AddPage<LoginVM>(Pages.Login);
                navigation.AddPage<WorkspaceVM>(Pages.Workspace);
                navigation.AddPage<CreateTicketVM>(Pages.CreateTicket);
                navigation.AddPage<TicketDetailVM>(Pages.TicketDetail);
                navigation.AddPage<CreateEditAccountVM>(Pages.CreateOrEditAccount);
                navigation.AddPage<EmployeeVM>(Pages.Employees);
                navigation.AddPage<TeamDashboardVM>(Pages.TeamDashboard);
                navigation.AddPage<RolePermissionsVM>(Pages.RolePermissions);
                navigation.AddPage<StatsVM>(Pages.Stats);
                navigation.AddPage<EmployeeStatsVM>(Pages.EmployeeStats);
                navigation.AddPage<WallboardVM>(Pages.Wallboard);
                navigation.AddPage<ClientsAndCompaniesVM>(Pages.ClientsAndCompanies);
                navigation.AddPage<ClientFormVM>(Pages.ClientForm);
                navigation.AddPage<CompanyFormVM>(Pages.CompanyForm);
                navigation.AddPage<TicketUrgencyVM>(Pages.TicketUrgencies);

                navigation.AddPage<ContactSupportVM>(Pages.ContactSupport);
                navigation.AddPage<TicketSupportVM>(Pages.TicketSupportList);
                navigation.AddPage<TicketSupportDetailVM>(Pages.TicketSupportDetail);

                // Une portée gardée pour toute la vie de l'application (services Scoped)
                var scope = AppHost.Services.CreateScope();
                _applicationScope = scope;

                var sp = scope.ServiceProvider;

                using (var seedScope = AppHost.Services.CreateScope())
                {
                    DemoSeeder.SeedIfEmpty(seedScope.ServiceProvider.GetRequiredService<AppDbContext>());
                }

                PreloadDatabase(sp);

                var translate = AppHost.Services.GetRequiredService<ITranslateService>();
                translate.SetLanguage("en");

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
        /// <summary>
        /// Executed in a background thread to preload the database and avoid delays when first accessing it.
        /// Generated by ChatGPT
        /// </summary>
        /// <param name="sp"></param>
        private void PreloadDatabase(IServiceProvider sp)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    await db.Database.CanConnectAsync();
                    await db.Users.AsNoTracking().AnyAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Préchargement BD échoué : {ex.Message}");
                }
            });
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
