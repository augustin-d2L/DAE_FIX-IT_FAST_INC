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
                        options.UseMySql(
                            connectionString,
                            ServerVersion.AutoDetect(connectionString)
                        );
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

                    // Session
                    services.AddSingleton<UserSession>();

                    // 5. Fenêtre principale
                    services.AddSingleton<MainWindow>();

                    // 6. ViewModels
                    services.AddTransient<LoginVM>();
                    services.AddTransient<DashboardVM>();
                    services.AddTransient<CreateTicketVM>();
                    services.AddTransient<TicketDetailVM>();
                    services.AddTransient<CreateAccountVM>();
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

                // Une portée gardée pour toute la vie de l'application (services Scoped)
                var scope = AppHost.Services.CreateScope();
                _applicationScope = scope;
                await InitializeRolesAsync(scope.ServiceProvider);

                // Fixtures de démo: upsert par Id (écrase ce qui est différent, crée ce qui manque).
                // TODO: retirer avant la release.
                try
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    await SeedDemoDataAsync(db);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Impossible de charger les données de démo:\n" + ex.GetBaseException().Message,
                                    "Fixtures", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                var sp = scope.ServiceProvider;
                var nav = sp.GetRequiredService<INavigationService>();

                nav.AddPage<LoginVM>(Pages.Login);
                nav.AddPage<DashboardVM>(Pages.Dashboard);
                nav.AddPage<CreateTicketVM>(Pages.CreateTicket);
                nav.AddPage<TicketDetailVM>(Pages.TicketDetail);
                nav.AddPage<CreateAccountVM>(Pages.CreateAccount);

                // Résoudre MainWindow avec ses dépendances et l'afficher (une seule fois)
                var mainWindow = _applicationScope.ServiceProvider.GetRequiredService<MainWindow>();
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

        // =====================================================================
        // FIXTURES DE DÉMO 
        // UPSERT:
        //   - Id déjà dans la BD  -> les champs sont ÉCRASÉS par les valeurs de la fixture.
        //   - Id pas dans la BD   -> la ligne est créée.
        //   - Lignes qui ne sont pas dans les fixtures -> on n'y touche pas.
        // Tout est fixe (IDs, dates, hash). Mot de passe des agents de démo: Qwerty123!
        // TODO: retirer avant la release.
        // =====================================================================
        private static async Task SeedDemoDataAsync(AppDbContext db)
        {
            const string demoPasswordHash = "AQAAAAIAAYagAAAAEFFi9AWdKbYJPV/oMR2yGz+8TU9fcuHRGSxzzu0M0trSI2jMhnUgFJGM+cmfXb2vpA==";

            // Upsert générique: trouve la ligne par Id, copie les valeurs de la fixture dessus, sinon l'ajoute.
            async Task Upsert<T>(IEnumerable<T> fixtures) where T : class
            {
                foreach (var fixture in fixtures)
                {
                    var id = db.Entry(fixture).Property("Id").CurrentValue;
                    var existing = await db.Set<T>().FindAsync(id);
                    if (existing == null)
                        db.Add(fixture);
                    else
                        db.Entry(existing).CurrentValues.SetValues(fixture); // EF ne fait un UPDATE que si une valeur a changé
                }
            }

            // ---------- Districts ----------
            await Upsert(new List<District>
            {
                new District { Id = 1, Name = "Réseau" },
                new District { Id = 2, Name = "Logiciel" },
                new District { Id = 3, Name = "Matériel" },
                new District { Id = 4, Name = "Sécurité" },
                new District { Id = 5, Name = "Utilisateur" },
            });
            await db.SaveChangesAsync();

            // ---------- Entreprises ----------
            await Upsert(new List<Company>
            {
                new Company { Id = 2, Name = "Boulangerie Le Fournil inc.", Address = "412 rue Racine Est, Chicoutimi, QC G7H 1S8" },
                new Company { Id = 3, Name = "Clinique Dentaire Bouchard", Address = "1250 boulevard Talbot, Saguenay, QC G7H 4B6" },
                new Company { Id = 4, Name = "Groupe Immobilier Laurentide", Address = "800 boulevard René-Lévesque Ouest, Montréal, QC H3B 1X9" },
                new Company { Id = 5, Name = "Transport Boréal ltée", Address = "95 rue des Forges, Sherbrooke, QC J1H 2C4" },
                new Company { Id = 6, Name = "Cabinet Comptable Morin & Associés", Address = "233 rue Saint-Joseph, Québec, QC G1K 3A9" },
                new Company { Id = 7, Name = "Quincaillerie Rivière-du-Loup", Address = "57 rue Lafontaine, Gatineau, QC J8P 3N5" },
            });
            await db.SaveChangesAsync();

            // ---------- Domaines + clients ----------
            await Upsert(new List<CompanyDomain>
            {
                new CompanyDomain { Id = 2, Domain = "fournil.ca", CompanyId = 2 },
                new CompanyDomain { Id = 3, Domain = "cliniquebouchard.com", CompanyId = 3 },
                new CompanyDomain { Id = 4, Domain = "laurentide-immo.ca", CompanyId = 4 },
                new CompanyDomain { Id = 5, Domain = "gilaurentide.com", CompanyId = 4 },
                new CompanyDomain { Id = 6, Domain = "transportboreal.qc.ca", CompanyId = 5 },
                new CompanyDomain { Id = 7, Domain = "morincpa.ca", CompanyId = 6 },
                new CompanyDomain { Id = 8, Domain = "quincaillerierdl.ca", CompanyId = 7 },
            });
            await Upsert(new List<Client>
            {
                new Client { Id = 2, Name = "Marie-Ève Tremblay", CompanyId = 2 },
                new Client { Id = 3, Name = "Jean-Philippe Gagnon", CompanyId = 2 },
                new Client { Id = 4, Name = "Dr Sylvain Bouchard", CompanyId = 3 },
                new Client { Id = 5, Name = "Isabelle Lavoie", CompanyId = 3 },
                new Client { Id = 6, Name = "Kevin Simard", CompanyId = 3 },
                new Client { Id = 7, Name = "Philippe Roy", CompanyId = 4 },
                new Client { Id = 8, Name = "Sophie Cloutier", CompanyId = 4 },
                new Client { Id = 9, Name = "Mathieu Pelletier", CompanyId = 4 },
                new Client { Id = 10, Name = "Nathalie Fortin", CompanyId = 5 },
                new Client { Id = 11, Name = "Éric Bélanger", CompanyId = 5 },
                new Client { Id = 12, Name = "Caroline Morin", CompanyId = 6 },
                new Client { Id = 13, Name = "Alexandre Côté", CompanyId = 6 },
                new Client { Id = 14, Name = "Réjean Ouellet", CompanyId = 7 },
            });
            await db.SaveChangesAsync();

            // ---------- Agents (utilisateurs) ----------
            var districtsById = await db.Set<District>().ToDictionaryAsync(d => d.Id);
            var agentDefs = new (string Id, string UserName, string Email, string SecurityStamp, string ConcurrencyStamp, int[] DistrictIds)[]
            {
                ("agent-lbergeron", "lbergeron", "lucie.bergeron@fix.it", "150110f1-06d6-5508-9c42-e46ce9ebbb00", "ebfe4523-94ee-5e98-bfbf-c4b6e1a96bed", new[] { 1, 2 }),
                ("agent-mcarrier", "mcarrier", "marc.carrier@fix.it", "87ec6135-c356-5297-b686-ed146ac0d084", "ed7f82cd-e7c5-5424-8ece-7e9dad487e8b", new[] { 3, 5 }),
                ("agent-ndesjardins", "ndesjardins", "nadia.desjardins@fix.it", "d9dcd6f6-2ed4-53ea-ab19-ff5781c9e577", "afe1f0bc-c1c4-5a85-a241-d4b391dc466a", new[] { 4, 3 }),
                ("agent-ptremblay", "ptremblay", "pascal.tremblay@fix.it", "17c385cc-1963-569a-9055-98f248b45204", "6efa7fae-b4a2-5236-be5e-4e94f260da8b", new[] { 1 }),
            };

            var agentIds = agentDefs.Select(a => a.Id).ToList();
            var existingUsers = await db.Users.Include(u => u.Districts)
                                              .Where(u => agentIds.Contains(u.Id))
                                              .ToDictionaryAsync(u => u.Id);

            foreach (var def in agentDefs)
            {
                if (!existingUsers.TryGetValue(def.Id, out var user))
                {
                    user = new User { Id = def.Id };
                    db.Users.Add(user);
                }

                // On écrase tous les champs avec ceux de la fixture
                user.UserName = def.UserName;
                user.NormalizedUserName = def.UserName.ToUpperInvariant();
                user.Email = def.Email;
                user.NormalizedEmail = def.Email.ToUpperInvariant();
                user.EmailConfirmed = true;
                user.PasswordHash = demoPasswordHash;
                user.SecurityStamp = def.SecurityStamp;
                user.ConcurrencyStamp = def.ConcurrencyStamp;
                user.IsAdmin = false;

                // Districts de l'agent = exactement ceux de la fixture
                foreach (var extra in user.Districts.Where(d => !def.DistrictIds.Contains(d.Id)).ToList())
                    user.Districts.Remove(extra);
                foreach (var districtId in def.DistrictIds.Where(id => user.Districts.All(d => d.Id != id)))
                    user.Districts.Add(districtsById[districtId]);
            }
            await db.SaveChangesAsync();

            // ---------- Tickets ----------
            // Statuts : 1 Ouvert, 2 En attente, 3 Resolu, 4 Ferme
            // Urgences: 1 Urgent, 2 Moyen, 3 Eleve, 4 Faible
            var usersById = await db.Users.Where(u => agentIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            Ticket T(int id, string title, string description, DateTime createdAt, DateTime? updatedAt, int level,
                     int clientId, int statusId, int urgencyId, int? districtId, string? agentId) => new Ticket
                     {
                         Id = id,
                         Title = title,
                         Description = description,
                         CreatedAt = createdAt,
                         UpdatedAt = updatedAt ?? createdAt,
                         IsEdited = updatedAt != null,
                         Level = level,
                         ClientId = clientId,
                         TicketStatusId = statusId,
                         TicketUrgencyId = urgencyId,
                         DistrictId = districtId,
                         // Navigation: EF remplit la bonne FK (UserId / UserId1) tout seul
                         User = agentId != null ? usersById[agentId] : null,
                     };

            var tickets = new List<Ticket>
            {
                T(1, "Imprimante réseau hors ligne",
                  "L'imprimante HP du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.",
                  new DateTime(2026, 11, 2, 13, 0, 0, DateTimeKind.Utc), null,
                  1, 2, 1, 3, 1, null),

                T(2, "Système de caisse figé pendant le rush",
                  "Le POS gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11h et 13h. Les clients font la file.",
                  new DateTime(2026, 11, 2, 14, 0, 0, DateTimeKind.Utc), null,
                  2, 3, 1, 1, 1, "agent-lbergeron"),

                T(3, "Impossible de se connecter au logiciel de dossiers patients",
                  "Message « identifiants invalides » pour toute la réception depuis la mise à jour de lundi. Le mot de passe a pourtant été réinitialisé deux fois.",
                  new DateTime(2026, 10, 31, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc),
                  2, 5, 2, 1, 1, "agent-ptremblay"),

                T(4, "Demande d'une nouvelle adresse courriel",
                  "On a engagé une nouvelle hygiéniste dentaire, il nous faudrait une adresse @cliniquebouchard.com pour elle avant lundi prochain.",
                  new DateTime(2026, 10, 30, 15, 0, 0, DateTimeKind.Utc), null,
                  1, 4, 1, 4, 1, null),

                T(5, "Radiographie numérique ne s'envoie plus au serveur",
                  "Le capteur fonctionne mais les images n'arrivent plus dans le dossier du patient. Erreur « timeout » après environ 30 secondes.",
                  new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc), null,
                  2, 6, 1, 3, 1, "agent-lbergeron"),

                T(6, "VPN qui coupe aux 10 minutes",
                  "Les courtiers en télétravail se font déconnecter du VPN régulièrement, ils perdent l'accès au CRM. Ça touche environ 8 personnes.",
                  new DateTime(2026, 10, 29, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 31, 15, 0, 0, DateTimeKind.Utc),
                  3, 7, 2, 3, 3, "agent-mcarrier"),

                T(7, "Mise à jour Windows bloquée à 35 %",
                  "Le poste de la réceptionniste reste bloqué sur l'écran de mise à jour depuis 2 heures. Je n'ose pas l'éteindre.",
                  new DateTime(2026, 10, 27, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 28, 15, 0, 0, DateTimeKind.Utc),
                  1, 8, 3, 2, 3, "agent-mcarrier"),

                T(8, "Courriels frauduleux reçus (hameçonnage)",
                  "Trois employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. Un d'eux a cliqué mais n'a rien entré.",
                  new DateTime(2026, 11, 2, 14, 30, 0, DateTimeKind.Utc), null,
                  3, 9, 1, 1, 3, "agent-mcarrier"),

                T(9, "Nouveau portable à configurer",
                  "Un nouveau directeur des ventes commence lundi. Il faut préparer son portable avec la suite Office, le VPN et l'accès aux dossiers partagés.",
                  new DateTime(2026, 10, 24, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 26, 15, 0, 0, DateTimeKind.Utc),
                  1, 9, 3, 4, 3, "agent-ndesjardins"),

                T(10, "GPS des camions ne remontent plus les positions",
                  "Depuis la nuit dernière, 6 camions sur 14 n'apparaissent plus sur la carte de suivi. Les chauffeurs, eux, voient leur GPS normalement.",
                  new DateTime(2026, 11, 2, 12, 0, 0, DateTimeKind.Utc), null,
                  3, 10, 1, 1, 4, "agent-ndesjardins"),

                T(11, "Wi-Fi faible à l'entrepôt",
                  "Les lecteurs de codes-barres perdent la connexion dans l'allée 4 et au fond de l'entrepôt. Ça ralentit beaucoup le chargement.",
                  new DateTime(2026, 10, 25, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 27, 15, 0, 0, DateTimeKind.Utc),
                  2, 11, 2, 2, 4, "agent-ndesjardins"),

                T(12, "Mot de passe oublié — logiciel comptable",
                  "Je n'arrive plus à ouvrir Sage depuis mon retour de vacances. Pouvez-vous réinitialiser mon accès ?",
                  new DateTime(2026, 10, 21, 15, 0, 0, DateTimeKind.Utc), null,
                  1, 12, 3, 4, 2, "agent-lbergeron"),

                T(13, "Sauvegarde nocturne en erreur depuis 3 jours",
                  "Le rapport de sauvegarde indique « échec » chaque matin. On est en pleine période de production des déclarations, on ne veut rien perdre.",
                  new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc), null,
                  3, 13, 1, 1, 2, "agent-lbergeron"),

                T(14, "Écran bleu à répétition sur un poste",
                  "Le poste de la comptable principale plante environ 3 fois par jour avec un écran bleu. Le code d'erreur change à chaque fois.",
                  new DateTime(2026, 10, 28, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 30, 15, 0, 0, DateTimeKind.Utc),
                  2, 12, 2, 2, 2, "agent-lbergeron"),

                T(15, "Scanner ne trouve plus le dossier partagé",
                  "Le scanner multifonction n'enregistre plus dans le dossier réseau « Numérisations ». Il affiche une erreur d'authentification.",
                  new DateTime(2026, 10, 13, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 16, 15, 0, 0, DateTimeKind.Utc),
                  1, 14, 4, 4, 5, "agent-mcarrier"),

                T(16, "Installation d'une deuxième caisse",
                  "On ouvre un deuxième comptoir le mois prochain. Il faut brancher une caisse supplémentaire et l'ajouter au système d'inventaire.",
                  new DateTime(2026, 10, 19, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 23, 15, 0, 0, DateTimeKind.Utc),
                  2, 14, 2, 2, 5, null),

                T(17, "Site web inaccessible",
                  "Notre site affiche « Erreur 503 » depuis 7h ce matin. On reçoit beaucoup d'appels de clients qui veulent commander pour la fin de semaine.",
                  new DateTime(2026, 10, 18, 15, 0, 0, DateTimeKind.Utc), null,
                  2, 2, 3, 1, 1, "agent-ptremblay"),

                T(18, "Téléphonie IP : écho sur les appels",
                  "Les clients entendent un écho quand on leur parle. Seulement sur les postes de la réception, les autres bureaux sont corrects.",
                  new DateTime(2026, 10, 8, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 12, 15, 0, 0, DateTimeKind.Utc),
                  2, 8, 4, 2, 3, "agent-ndesjardins"),

                T(19, "Demande de formation sur la nouvelle plateforme",
                  "Quelques employés aimeraient une courte formation sur la nouvelle plateforme de rendez-vous en ligne avant le lancement.",
                  new DateTime(2026, 10, 3, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 5, 15, 0, 0, DateTimeKind.Utc),
                  1, 4, 4, 4, 1, "agent-ptremblay"),

                T(20, "Client sans district assigné — à classer",
                  "Appel entrant d'un nouveau client : le courriel ne fonctionne pas depuis son nouveau bureau. À préciser la région avant l'assignation.",
                  new DateTime(2026, 11, 2, 14, 50, 0, DateTimeKind.Utc), null,
                  1, 10, 1, 2, null, null),

            };

            foreach (var fixture in tickets)
            {
                var existing = await db.Tickets.FindAsync(fixture.Id);
                if (existing == null)
                {
                    db.Tickets.Add(fixture);
                }
                else
                {
                    db.Entry(existing).CurrentValues.SetValues(fixture);
                    existing.User = fixture.User; // l'agent aussi est écrasé
                }
            }
            await db.SaveChangesAsync();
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