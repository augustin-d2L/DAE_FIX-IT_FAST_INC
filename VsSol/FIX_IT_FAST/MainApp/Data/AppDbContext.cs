using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MainApp.Data.Context
{
    public class AppDbContext : IdentityDbContext<User, Role, string>
    {
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketHistory> TicketHistories { get; set; }
        public DbSet<Config> Config { get; set; }
        public DbSet<TicketReferee> TicketReferees { get; set; }
        public DbSet<TicketRelated> TicketRelateds { get; set; }

        public DbSet<CommentType> CommentTypes { get; set; }

        public DbSet<TicketUrgency> TicketUrgencies { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Company> Company { get; set; }

        public DbSet<CompanyDomain> CompanyDomains { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(u => u.NormalizedEmail).IsUnique();
                e.HasOne(u => u.Role)
                 .WithMany(r => r.Users)
                 .HasForeignKey(u => u.RoleId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
            });
            modelBuilder.Entity<Role>(e =>
            {
                e.Property(r => r.Name).IsRequired();
                e.HasIndex(r => r.Level);
            });

            modelBuilder.Entity<Company>(e =>
            {
                e.Property(c => c.Name).IsRequired();
                e.Property(c => c.Address).IsRequired();
                e.HasIndex(c => c.Name).IsUnique();
                e.HasMany(c => c.Clients).WithOne(c => c.Company)
                 .HasForeignKey(c => c.CompanyId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CompanyDomain>(e =>
            {
                e.Property(d => d.Domain).IsRequired().HasMaxLength(255);
                e.HasIndex(d => d.Domain).IsUnique();
            });

            modelBuilder.Entity<Client>(e =>
            {
                e.Property(c => c.Name).IsRequired();
                e.Property(c => c.Email).IsRequired();
                e.HasIndex(c => c.Email).IsUnique();
            });

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<District>(e =>
            {
                e.Property(d => d.Name).IsRequired();
                e.HasIndex(d => d.Name).IsUnique();
            });



            modelBuilder.Entity<TicketUrgency>(e =>
            {
                e.Property(u => u.Name).IsRequired().HasMaxLength(50);
                e.HasIndex(u => u.Name).IsUnique();
            });

            modelBuilder.Entity<Ticket>(e =>
            {
                e.Property(t => t.Title).IsRequired().HasMaxLength(250);
                e.Property(t => t.Description).IsRequired().HasMaxLength(500);

                e.HasOne(t => t.Client).WithMany(c => c.Tickets)
                 .HasForeignKey(t => t.ClientId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(t => t.AssignedTo).WithMany(u => u.Tickets)
                 .HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.SetNull);
                e.HasOne(t => t.CreatedBy).WithMany()
                 .HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(t => t.District).WithMany()
                 .HasForeignKey(t => t.DistrictId).IsRequired().OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(t => new { t.DistrictId, t.Level });

                // relation 1 for 1 with TicketReferee. Foreign key is TicketReferee.TicketId
                // *pas de Referee si pas de ticket
                // Deleting ticket cascade ticketreferee.
                e.HasOne(t => t.TicketReferee)
                 .WithOne(tr => tr.Ticket)
                 .HasForeignKey<TicketReferee>(tr => tr.TicketId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TicketHistory>(e =>
            {
                e.Property(h => h.FieldName)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(h => h.ChangedAt)
                    .IsRequired();

                e.HasOne(h => h.Ticket)
                    .WithMany(t => t.Histories)
                    .HasForeignKey(h => h.TicketId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(h => h.User)
                    .WithMany()
                    .HasForeignKey(h => h.UserId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(h => new { h.TicketId, h.ChangedAt });
            });


            modelBuilder.Entity<TicketReferee>(e =>
            {
                e.HasOne(tr => tr.LevelOneUser).WithMany()
                 .HasForeignKey(tr => tr.LevelOneUserId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(tr => tr.LevelTwoUser).WithMany()
                 .HasForeignKey(tr => tr.LevelTwoUserId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(tr => tr.LevelThreeUser).WithMany()
                 .HasForeignKey(tr => tr.LevelThreeUserId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TicketRelated>(e =>
            {
                e.HasKey(r => new { r.TicketId, r.TicketLinkId });

                e.HasOne(r => r.Ticket)
                 .WithMany(t => t.TicketRelated)
                 .HasForeignKey(r => r.TicketId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.ToTable(t => t.HasCheckConstraint("CK_TicketRelated_NoSelf", "TicketId <> TicketLinkId"));
            });


            modelBuilder.Entity<Comment>(e =>
            {
                e.Property(c => c.Content).IsRequired().HasMaxLength(250);
                e.HasOne(c => c.Ticket)
                 .WithMany(t => t.Comments)
                 .HasForeignKey(c => c.TicketId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<CommentType>(e =>
            {
                e.Property(ct => ct.Name).IsRequired().HasMaxLength(100);
                e.Property(ct => ct.Color).IsRequired().HasMaxLength(7);
            });

            SeedTicketUrgency(modelBuilder.Entity<TicketUrgency>());
            SeedCommentType(modelBuilder.Entity<CommentType>());

            SeedUsers(modelBuilder.Entity<User>());
            SeedRoles(modelBuilder.Entity<Role>());
            SeedDistricts(modelBuilder.Entity<District>());
            SeedDistrictUsers(modelBuilder);

            SeedCompaniesDomains(modelBuilder.Entity<CompanyDomain>());
            SeedCompanies(modelBuilder.Entity<Company>());
            SeedClients(modelBuilder.Entity<Client>());

            SeedTicketRelated(modelBuilder.Entity<TicketRelated>());
            SeedTickets(modelBuilder.Entity<Ticket>());
            SeedCommentsOnTickets(modelBuilder.Entity<Comment>());
            SeedConfig(modelBuilder.Entity<Config>());
            SeedTicketReferee(modelBuilder.Entity<TicketReferee>());

        }

        private static void SeedTicketUrgency(EntityTypeBuilder<TicketUrgency> builder)
        {
            var urgency1 = new TicketUrgency { Id = 1, Name = "Urgent", Priority = 4, DelayInHours = 2 };
            var urgency2 = new TicketUrgency { Id = 2, Name = "Moyen", Priority = 2,  DelayInHours = 4 };
            var urgency3 = new TicketUrgency { Id = 3, Name = "Eleve", Priority = 3,  DelayInHours = 8 };
            var urgency4 = new TicketUrgency { Id = 4, Name = "Faible", Priority = 1, DelayInHours = 48 };
            builder.HasData(urgency1, urgency2, urgency3, urgency4);
        }



        private static void SeedUsers(EntityTypeBuilder<User> builder)
        {
            PasswordHasher<User> ph = new PasswordHasher<User>();

            var admin = new User()
            {
                Id = "1",
                Email = "adminfixit@fix.it",
                EmailConfirmed = true,
                UserName = "Admin",

                NormalizedUserName = "Admin".ToUpper(),
                NormalizedEmail = "adminfixit@fix.it".ToUpper(),
                IsAdmin = true,
                RoleId = "1"

            };

            var agent1 = new User()
            {
                Id = "2",
                Email = "1@fix.it",
                EmailConfirmed = true,
                UserName = "1",
                NormalizedUserName = "1".ToUpper(),
                NormalizedEmail = "1@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "2"

            };
            var agent2 = new User()
            {
                Id = "3",
                Email = "2@fix.it",
                EmailConfirmed = true,
                UserName = "2",
                NormalizedUserName = "2".ToUpper(),
                NormalizedEmail = "2@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "3"

            };

            var agent3 = new User()
            {
                Id = "4",
                Email = "3@fix.it",
                EmailConfirmed = true,
                UserName = "3",
                NormalizedUserName = "3".ToUpper(),
                NormalizedEmail = "3@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "4"

            };

            var teamlead1 = new User()
            {
                Id = "5",
                Email = "t1@fix.it",
                EmailConfirmed = true,
                UserName = "t1",
                NormalizedUserName = "t1".ToUpper(),
                NormalizedEmail = "t1@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "5"

            };

            var teamlead2 = new User()
            {
                Id = "6",
                Email = "t2@fix.it",
                EmailConfirmed = true,
                UserName = "t2",
                NormalizedUserName = "t2".ToUpper(),
                NormalizedEmail = "t2@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "6"
            };

            var teamlead3 = new User()
            {
                Id = "7",
                Email = "t3@fix.it",
                EmailConfirmed = true,
                UserName = "t3",
                NormalizedUserName = "t3".ToUpper(),
                NormalizedEmail = "t3@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "7"
            };

            var agent11 = new User()
            {
                Id = "8",
                Email = "11@fix.it",
                EmailConfirmed = true,
                UserName = "11",
                NormalizedUserName = "11".ToUpper(),
                NormalizedEmail = "11@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "2"

            };
            var agent22 = new User()
            {
                Id = "9",
                Email = "22@fix.it",
                EmailConfirmed = true,
                UserName = "22",
                NormalizedUserName = "22".ToUpper(),
                NormalizedEmail = "22@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "3"

            };

            var agent33 = new User()
            {
                Id = "10",
                Email = "33@fix.it",
                EmailConfirmed = true,
                UserName = "33",
                NormalizedUserName = "33".ToUpper(),
                NormalizedEmail = "33@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "4"

            };



            admin.PasswordHash = ph.HashPassword(admin, "admin");

            agent1.PasswordHash = ph.HashPassword(agent1, "1");
            agent2.PasswordHash = ph.HashPassword(agent2, "2");
            agent3.PasswordHash = ph.HashPassword(agent3, "3");
            agent11.PasswordHash = ph.HashPassword(agent11, "11");
            agent22.PasswordHash = ph.HashPassword(agent22, "22");
            agent33.PasswordHash = ph.HashPassword(agent33, "33");

            teamlead1.PasswordHash = ph.HashPassword(teamlead1, "t1");
            teamlead2.PasswordHash = ph.HashPassword(teamlead2, "t2");
            teamlead3.PasswordHash = ph.HashPassword(teamlead3, "t3");

            // compte pour l'écran stats dans le call center
            var display = new User()
            {
                Id = "11",
                Email = "display@fix.it",
                EmailConfirmed = true,
                UserName = "display",
                NormalizedUserName = "display".ToUpper(),
                NormalizedEmail = "display@fix.it".ToUpper(),
                IsAdmin = false,
                RoleId = "8"
            };
            display.PasswordHash = ph.HashPassword(display, "display");

            builder.HasData(admin, agent1, agent2, agent3, agent11, agent22, agent33, teamlead1, teamlead2, teamlead3, display);

        }

        private static void SeedConfig(EntityTypeBuilder<Config> builder)
        {
            var config = new Config { Id = 1, MaxTicketLevel = 3 };
            builder.HasData(config);
        }
        private static void SeedCommentType(EntityTypeBuilder<CommentType> builder)
        {
            var commentType1 = new CommentType { Id = 1, Name = "Action", Color = "#00FF00" };
            var commentType2 = new CommentType { Id = 2, Name = "Note", Color = "#666666" };
            builder.HasData(commentType1, commentType2);
        }

        private static void SeedCompanies(EntityTypeBuilder<Company> builder)
        {
            var company1 = new Company { Id = 1, Name = "Entreprise test", Address = "123 rue de test" };
            var company2 = new Company { Id = 2, Name = "Boulangerie Le Fournil inc.", Address = "412 rue Racine Est, Chicoutimi, QC G7H 1S8" };
            var company3 = new Company { Id = 3, Name = "Clinique Dentaire Bouchard", Address = "1250 boulevard Talbot, Saguenay, QC G7H 4B6" };
            var company4 = new Company { Id = 4, Name = "Groupe Immobilier Laurentide", Address = "800 boulevard René-Lévesque Ouest, Montréal, QC H3B 1X9" };
            var company5 = new Company { Id = 5, Name = "Transport Boréal ltée", Address = "95 rue des Forges, Sherbrooke, QC J1H 2C4" };
            var company6 = new Company { Id = 6, Name = "Cabinet Comptable Morin & Associés", Address = "233 rue Saint-Joseph, Québec, QC G1K 3A9" };
            var company7 = new Company { Id = 7, Name = "Quincaillerie Rivière-du-Loup", Address = "57 rue Lafontaine, Gatineau, QC J8P 3N5" };
            builder.HasData(company1, company2, company3, company4, company5, company6, company7);
        }

        private static void SeedCompaniesDomains(EntityTypeBuilder<CompanyDomain> builder)
        {
            var companyDomain1 = new CompanyDomain { Id = 1, Domain = "test.test", CompanyId = 1 };
            var companyDomain2 = new CompanyDomain { Id = 2, Domain = "fournil.ca", CompanyId = 2 };
            var companyDomain3 = new CompanyDomain { Id = 3, Domain = "cliniquebouchard.com", CompanyId = 3 };
            var companyDomain4 = new CompanyDomain { Id = 4, Domain = "laurentide-immo.ca", CompanyId = 4 };
            var companyDomain5 = new CompanyDomain { Id = 5, Domain = "gilaurentide.com", CompanyId = 4 };
            var companyDomain6 = new CompanyDomain { Id = 6, Domain = "transportboreal.qc.ca", CompanyId = 5 };
            var companyDomain7 = new CompanyDomain { Id = 7, Domain = "morincpa.ca", CompanyId = 6 };
            var companyDomain8 = new CompanyDomain { Id = 8, Domain = "quincaillerierdl.ca", CompanyId = 7 };
            builder.HasData(companyDomain1, companyDomain2, companyDomain3, companyDomain4, companyDomain5, companyDomain6, companyDomain7, companyDomain8);
        }

        private static void SeedDistricts(EntityTypeBuilder<District> builder)
        {
            var district1 = new District { Id = 1, Name = "Réseau" };
            var district2 = new District { Id = 2, Name = "Logiciel" };
            var district3 = new District { Id = 3, Name = "Matériel" };
            var district4 = new District { Id = 4, Name = "Sécurité" };
            var district5 = new District { Id = 5, Name = "Utilisateur" };
            builder.HasData(district1, district2, district3, district4, district5);
        }

        private static void SeedClients(EntityTypeBuilder<Client> builder)
        {
            var client1 = new Client { Id = 1, Name = "Client Test", CompanyId = 1, Email = "client.test@example.com" };
            var client2 = new Client { Id = 2, Name = "Thomas Thomas", CompanyId = 2, Email = "thomas.thomas@example.com" };
            var client3 = new Client { Id = 3, Name = "Marie-Ève Tremblay", CompanyId = 2, Email = "marie-eve.tremblay@example.com" };
            var client4 = new Client { Id = 4, Name = "Jean-Philippe Gagnon", CompanyId = 2, Email = "jean-philippe.gagnon@example.com" };
            var client5 = new Client { Id = 5, Name = "Dr Sylvain Bouchard", CompanyId = 3, Email = "sylvain.bouchard@example.com" };
            var client6 = new Client { Id = 6, Name = "Isabelle Lavoie", CompanyId = 3, Email = "isabelle.lavoie@example.com" };
            var client7 = new Client { Id = 7, Name = "Kevin Simard", CompanyId = 3, Email = "kevin.simard@example.com" };
            var client8 = new Client { Id = 8, Name = "Philippe Roy", CompanyId = 4, Email = "philippe.roy@example.com" };
            var client9 = new Client { Id = 9, Name = "Sophie Cloutier", CompanyId = 4, Email = "sophie.cloutier@example.com" };
            var client10 = new Client { Id = 10, Name = "Nathalie Fortin", CompanyId = 5, Email = "nathalie.fortin@example.com" };
            var client11 = new Client { Id = 11, Name = "Éric Bélanger", CompanyId = 5, Email = "eric.belanger@example.com" };
            var client12 = new Client { Id = 12, Name = "Caroline Morin", CompanyId = 6, Email = "caroline.morin@example.com" };
            var client13 = new Client { Id = 13, Name = "Alexandre Côté", CompanyId = 6, Email = "alexandre.cote@example.com" };
            var client14 = new Client { Id = 14, Name = "Réjean Ouellet", CompanyId = 7, Email = "rejean.ouellet@example.com" };
            builder.HasData(client1, client2, client3, client4, client5, client6, client7, client8, client9, client10, client11, client12, client13, client14);
        }

        private static void SeedTickets(EntityTypeBuilder<Ticket> builder)
        {
            var ticket1 = new Ticket { Id = 1, Title = "Imprimante réseau hors ligne", Description = "L'imprimante HP du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.", CreatedAt = new DateTime(2026, 11, 2, 13, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 2, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 3, DistrictId = 1, AssignedToId = "2", CreatedById = "2", };
            var ticket2 = new Ticket { Id = 2, Title = "Système de caisse figé pendant le rush", Description = "Le POS gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11h et 13h. Les clients font la file.", CreatedAt = new DateTime(2026, 11, 2, 14, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 3, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 1, CreatedById = "1", };
            var ticket3 = new Ticket { Id = 3, Title = "Impossible de se connecter au logiciel de dossiers patients", Description = "Message « identifiants invalides » pour toute la réception depuis la mise à jour de lundi. Le mot de passe a pourtant été réinitialisé deux fois.", CreatedAt = new DateTime(2026, 10, 31, 15, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 5, TicketStatus = TicketStatus.RESOLVED, TicketUrgencyId = 1, DistrictId = 1, CreatedById = "2", };
            var ticket4 = new Ticket { Id = 4, Title = "Demande d'une nouvelle adresse courriel", Description = "On a engagé une nouvelle hygiéniste dentaire, il nous faudrait une adresse @cliniquebouchard.com pour elle avant lundi prochain.", CreatedAt = new DateTime(2026, 10, 30, 15, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 4, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 4, DistrictId = 1, AssignedToId = "2", CreatedById = "2", };
            var ticket5 = new Ticket { Id = 5, Title = "Radiographie numérique ne s'envoie plus au serveur", Description = "Le capteur fonctionne mais les images n'arrivent plus dans le dossier du patient. Erreur « timeout » après environ 30 secondes.", CreatedAt = new DateTime(2026, 11, 1, 15, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 6, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 3, DistrictId = 1, CreatedById = "2", };
            var ticket6 = new Ticket { Id = 6, Title = "VPN qui coupe aux 10 minutes", Description = "Les courtiers en télétravail se font déconnecter du VPN régulièrement, ils perdent l'accès au CRM. Ça touche environ 8 personnes.", CreatedAt = new DateTime(2026, 10, 29, 15, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 10, 31, 15, 0, 0, DateTimeKind.Utc), Level = 3, ClientId = 7, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 3, DistrictId = 3, AssignedToId = "4", CreatedById = "2", };
            var ticket7 = new Ticket { Id = 7, Title = "Mise à jour Windows bloquée à 35 %", Description = "Le poste de la réceptionniste reste bloqué sur l'écran de mise à jour depuis 2 heures. Je n'ose pas l'éteindre.", CreatedAt = new DateTime(2026, 10, 27, 15, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 10, 28, 15, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 8, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 2, AssignedToId = "2", CreatedById = "2", };
            var ticket8 = new Ticket { Id = 8, Title = "Courriels frauduleux reçus (hameçonnage)", Description = "Trois employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. Un d'eux a cliqué mais n'a rien entré.", CreatedAt = new DateTime(2026, 11, 2, 14, 30, 0, DateTimeKind.Utc), Level = 3, ClientId = 9, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 3, AssignedToId = "4", CreatedById = "2", };
            var ticket9 = new Ticket { Id = 9, Title = "Problème de synchronisation des fichiers sur le serveur", Description = "Certains fichiers partagés sur le serveur ne se synchronisent pas correctement entre les différents postes. Les utilisateurs signalent des versions obsolètes.", CreatedAt = new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 10, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 2, AssignedToId = "3", CreatedById = "2", };
            var ticket10 = new Ticket { Id = 10, Title = "Problème de connexion à l'application mobile", Description = "Les utilisateurs de l'application mobile ne peuvent pas se connecter depuis la dernière mise à jour. Ils reçoivent un message d'erreur indiquant que le serveur est introuvable.", CreatedAt = new DateTime(2026, 11, 3, 11, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 11, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 2, AssignedToId = "2", CreatedById = "2", };
            var ticket11 = new Ticket { Id = 11, Title = "Problème de performance du site web", Description = "Le site web de l'entreprise est très lent à charger et certains utilisateurs signalent des erreurs 500. Le problème semble affecter tous les navigateurs.", CreatedAt = new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 12, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 2, AssignedToId = "3", CreatedById = "2", };
            var ticket12 = new Ticket { Id = 12, Title = "Problème de sauvegarde des données", Description = "Le système de sauvegarde automatique ne fonctionne pas correctement. Les dernières sauvegardes datent de plus d'une semaine et certains fichiers sont manquants.", CreatedAt = new DateTime(2026, 11, 3, 13, 0, 0, DateTimeKind.Utc), Level = 3, ClientId = 13, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 3, DistrictId = 2, AssignedToId = "4", CreatedById = "2", };
            var ticket13 = new Ticket { Id = 13, Title = "Problème de configuration du réseau", Description = "Certains postes ne peuvent pas accéder à Internet et d'autres ont des problèmes de connexion intermittente. Le problème semble affecter plusieurs sous-réseaux.", CreatedAt = new DateTime(2026, 11, 3, 14, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 14, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 1, AssignedToId = "3", CreatedById = "2", };
            var ticket14 = new Ticket { Id = 14, Title = "Problème de compatibilité logicielle", Description = "Une application métier critique ne fonctionne plus après la dernière mise à jour du système d'exploitation. Les utilisateurs signalent des plantages fréquents.", CreatedAt = new DateTime(2026, 11, 3, 15, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 2, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 2, AssignedToId = "2", CreatedById = "2", };
            var ticket15 = new Ticket { Id = 15, Title = "Problème de sécurité du système", Description = "Une vulnérabilité critique a été détectée dans le système. Il est urgent de mettre à jour les logiciels et de vérifier les journaux d'accès.", CreatedAt = new DateTime(2026, 11, 3, 16, 0, 0, DateTimeKind.Utc), Level = 3, ClientId = 3, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 4, AssignedToId = "4", CreatedById = "2", };
            var ticket16 = new Ticket { Id = 16, Title = "Problème de configuration du serveur", Description = "Le serveur principal ne répond plus aux requêtes. Les services hébergés sur ce serveur sont indisponibles.", CreatedAt = new DateTime(2026, 11, 3, 17, 0, 0, DateTimeKind.Utc), Level = 3, ClientId = 4, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 1, AssignedToId = "4", CreatedById = "2", };
            var ticket17 = new Ticket { Id = 17, Title = "Problème de mise à jour du firmware", Description = "Le firmware des équipements réseau n'a pas été mis à jour depuis plusieurs mois. Il est nécessaire de planifier une mise à jour pour corriger des bugs connus.", CreatedAt = new DateTime(2026, 11, 3, 18, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 5, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 1, AssignedToId = "3", CreatedById = "2", };
            var ticket18 = new Ticket { Id = 18, Title = "Problème de configuration des permissions", Description = "Certains utilisateurs n'ont pas accès à certaines fonctionnalités de l'application. Il est nécessaire de vérifier et de corriger les permissions.", CreatedAt = new DateTime(2026, 11, 3, 19, 0, 0, DateTimeKind.Utc), Level = 1, ClientId = 6, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 3, DistrictId = 2, AssignedToId = "2", CreatedById = "2" };
            var ticket19 = new Ticket { Id = 19, Title = "Problème de synchronisation des bases de données", Description = "Les bases de données ne se synchronisent pas correctement entre les différents serveurs. Il est nécessaire de vérifier les logs et de corriger le problème.", CreatedAt = new DateTime(2026, 11, 3, 20, 0, 0, DateTimeKind.Utc), Level = 2, ClientId = 7, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 2, DistrictId = 1, AssignedToId = "3", CreatedById = "2", };
            var ticket20 = new Ticket { Id = 20, Title = "Problème de configuration des sauvegardes", Description = "Le système de sauvegarde n'est pas configuré correctement. Il est nécessaire de vérifier les paramètres et de corriger la configuration.", CreatedAt = new DateTime(2026, 11, 3, 21, 0, 0, DateTimeKind.Utc), Level = 3, ClientId = 8, TicketStatus = TicketStatus.IN_PROGRESS, TicketUrgencyId = 1, DistrictId = 2, AssignedToId = "4", CreatedById = "2", };

            builder.HasData(ticket1, ticket2, ticket3, ticket4, ticket5, ticket6, ticket7, ticket8, ticket9, ticket10, ticket11, ticket12, ticket13, ticket14, ticket15, ticket16, ticket17, ticket18, ticket19, ticket20);

        }

        private static void SeedCommentsOnTickets(EntityTypeBuilder<Comment> builder)
        {
            var comment1 = new Comment { Id = 1, Content = "Nous avons redémarré l'imprimante et vérifié les câbles réseau. Le problème persiste.", PostedAt = new DateTime(2026, 11, 2, 13, 30, 0, DateTimeKind.Utc), TicketId = 1, UserId = "2", IsUseful = true, CommentTypeId = 1 };
            var comment2 = new Comment { Id = 2, Content = "Nous avons contacté le fournisseur de l'imprimante pour obtenir de l'aide. Ils nous ont demandé de vérifier les paramètres réseau.", PostedAt = new DateTime(2026, 11, 2, 14, 0, 0, DateTimeKind.Utc), TicketId = 1, UserId = "1", IsUseful = false, CommentTypeId = 1 };
            var comment3 = new Comment { Id = 3, Content = "Le fournisseur a confirmé qu'il y a un problème avec le serveur d'impression. Ils travaillent à le résoudre.", PostedAt = new DateTime(2026, 11, 2, 14, 30, 0, DateTimeKind.Utc), TicketId = 1, UserId = "1", IsUseful = false, CommentTypeId = 1 };
            builder.HasData(comment1, comment2, comment3);
        }


        private static void SeedDistrictUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Districts)
                .WithMany(d => d.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "DistrictUser",
                    j => j
                        .HasOne<District>()
                        .WithMany()
                        .HasForeignKey("DistrictsId"),

                    j => j
                        .HasOne<User>()
                        .WithMany()
                        .HasForeignKey("UsersId"),

                    j =>
                    {
                        j.HasData(
                            new { UsersId = "2", DistrictsId = 1 },
                            new { UsersId = "2", DistrictsId = 2 },

                            new { UsersId = "3", DistrictsId = 3 },
                            new { UsersId = "3", DistrictsId = 5 },

                            new { UsersId = "4", DistrictsId = 4 },
                            new { UsersId = "4", DistrictsId = 3 },

                            new { UsersId = "5", DistrictsId = 1 }
                        );
                    });
        }



        private static void SeedRoles(EntityTypeBuilder<Role> builder)
        {
            var admin = new Role()
            {
                Id = "1",
                Name = "admin",
                NormalizedName = "admin".ToUpper(),
                Permissions = Permission.ALL
            };

            var n1 = new Role()
            {
                IsTechnician = true,
                Id = "2",
                Name = "n1",
                Level = 1,
                NormalizedName = "n1".ToUpper(),
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.CREATE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var n2 = new Role()
            {
                IsTechnician = true,
                Id = "3",
                Name = "n2",
                Level = 2,
                NormalizedName = "n2".ToUpper(),
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.TAKE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var n3 = new Role()
            {
                IsTechnician = true,
                Id = "4",
                Name = "n3",
                Level = 3,
                NormalizedName = "n3".ToUpper(),
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.TAKE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var teamLeadPermission = PermissionExtensions.CombinePermission(new List<Permission> { Permission.ASSIGN_TICKET, Permission.ESCALATE_TICKET, Permission.EDIT_TICKET });

            var teamLead1 = new Role()
            {
                Id = "5",
                Name = "Team Lead N1",
                NormalizedName = "team_lead_n1".ToUpper(),
                Permissions = teamLeadPermission,
                Level = 1
            };

            var teamLead2 = new Role()
            {
                Id = "6",
                Name = "Team Lead N2",
                NormalizedName = "team_lead_n2".ToUpper(),
                Permissions = teamLeadPermission,
                Level = 2
            };

            var teamLead3 = new Role()
            {
                Id = "7",
                Name = "Team Lead N3",
                NormalizedName = "team_lead_n3".ToUpper(),
                Permissions = teamLeadPermission,
                Level = 3
            };

            var display = new Role()
            {
                Id = "8",
                Name = "Display",
                NormalizedName = "display".ToUpper(),
                Permissions = Permission.VIEW_WALLBOARD
            };

            builder.HasData(admin, n1, n2, n3, teamLead1, teamLead2, teamLead3, display);
        }

        private void SeedTicketReferee(EntityTypeBuilder<TicketReferee> builder)
        {
            var ticketReferee1 = new TicketReferee { Id = 1, TicketId = 1, LevelOneUserId = "2" };
            var ticketReferee2 = new TicketReferee { Id = 2, TicketId = 2, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee3 = new TicketReferee { Id = 3, TicketId = 3, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee4 = new TicketReferee { Id = 4, TicketId = 4, LevelOneUserId = "2", };
            var ticketReferee5 = new TicketReferee { Id = 5, TicketId = 5, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee6 = new TicketReferee { Id = 6, TicketId = 6, LevelOneUserId = "2" };
            var ticketReferee7 = new TicketReferee { Id = 7, TicketId = 7, LevelOneUserId = "2", LevelTwoUserId = "3", LevelThreeUserId = "4" };
            var ticketReferee8 = new TicketReferee { Id = 8, TicketId = 8, LevelOneUserId = "2", LevelTwoUserId = "3" };
            var ticketReferee9 = new TicketReferee { Id = 9, TicketId = 9, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee10 = new TicketReferee { Id = 10, TicketId = 10, LevelOneUserId = "2", };
            var ticketReferee11 = new TicketReferee { Id = 11, TicketId = 11, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee12 = new TicketReferee { Id = 12, TicketId = 12, LevelOneUserId = "2", LevelTwoUserId = "3", LevelThreeUserId = "4" };
            var ticketReferee13 = new TicketReferee { Id = 13, TicketId = 13, LevelOneUserId = "2", LevelTwoUserId = "3" };
            var ticketReferee14 = new TicketReferee { Id = 14, TicketId = 14, LevelOneUserId = "2" };
            var ticketReferee15 = new TicketReferee { Id = 15, TicketId = 15, LevelOneUserId = "2", LevelTwoUserId = "3", LevelThreeUserId = "4" };
            var ticketReferee16 = new TicketReferee { Id = 16, TicketId = 16, LevelOneUserId = "2", LevelTwoUserId = "3", LevelThreeUserId = "4" };
            var ticketReferee17 = new TicketReferee { Id = 17, TicketId = 17, LevelOneUserId = "2", LevelTwoUserId = "3" };
            var ticketReferee18 = new TicketReferee { Id = 18, TicketId = 18, LevelOneUserId = "2" };
            var ticketReferee19 = new TicketReferee { Id = 19, TicketId = 19, LevelOneUserId = "2", LevelTwoUserId = "3", };
            var ticketReferee20 = new TicketReferee { Id = 20, TicketId = 20, LevelOneUserId = "2", LevelTwoUserId = "3", LevelThreeUserId = "4" };

            builder.HasData(ticketReferee1, ticketReferee2, ticketReferee3, ticketReferee4, ticketReferee5, ticketReferee6, ticketReferee7, ticketReferee8, ticketReferee9, ticketReferee10, ticketReferee11, ticketReferee12, ticketReferee13, ticketReferee14, ticketReferee15, ticketReferee16, ticketReferee17, ticketReferee18, ticketReferee19, ticketReferee20);
        }


        private static void SeedTicketRelated(EntityTypeBuilder<TicketRelated> builder)
        {
            builder.HasData(new TicketRelated { TicketId = 1, TicketLinkId = 2 });
        }


    }
}
