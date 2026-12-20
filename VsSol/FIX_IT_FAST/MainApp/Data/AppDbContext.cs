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
        public DbSet<TicketImage> TicketImages { get; set; }
        public DbSet<KnowledgeCategory> KnowledgeCategories { get; set; }
        public DbSet<KnowledgeArticle> KnowledgeArticles { get; set; }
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
            modelBuilder.Entity<KnowledgeCategory>(e =>
            {
                e.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(c => c.Description)
                    .HasMaxLength(500);

                e.HasIndex(c => c.Name)
                    .IsUnique();

                e.HasData(
                    new KnowledgeCategory
                    {
                        Id = 1,
                        Name = "Network",
                        Description = "Network and connectivity issues"
                    },
                    new KnowledgeCategory
                    {
                        Id = 2,
                        Name = "Software",
                        Description = "Software and application issues"
                    },
                    new KnowledgeCategory
                    {
                        Id = 3,
                        Name = "Hardware",
                        Description = "Computer and equipment issues"
                    },
                    new KnowledgeCategory
                    {
                        Id = 4,
                        Name = "Security",
                        Description = "Security and access issues"
                    },
                    new KnowledgeCategory
                    {
                        Id = 5,
                        Name = "Other",
                        Description = "Other technical issues"
                    }
                );
            });

            modelBuilder.Entity<KnowledgeArticle>(e =>
            {
                e.Property(a => a.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                e.Property(a => a.Problem)
                    .IsRequired()
                    .HasMaxLength(2000);

                e.Property(a => a.Solution)
                    .IsRequired()
                    .HasMaxLength(5000);

                e.Property(a => a.Keywords)
                    .HasMaxLength(500);

                e.Property(a => a.CreatedAt)
                    .IsRequired();

                e.Property(a => a.UpdatedAt)
                    .IsRequired();

                e.HasIndex(a => a.Title);

                e.HasOne(a => a.Category)
                    .WithMany(c => c.Articles)
                    .HasForeignKey(a => a.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.CreatedBy)
                    .WithMany()
                    .HasForeignKey(a => a.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.SourceTicket)
                    .WithMany()
                    .HasForeignKey(a => a.SourceTicketId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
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
                e.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                e.HasIndex(u => u.Name).IsUnique();

                e.HasIndex(u => u.Priority).IsUnique();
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

                e.Property(h => h.ActionId)
                    .IsRequired(false);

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

                e.HasIndex(h => new { h.TicketId, h.ActionId });
            });
            modelBuilder.Entity<TicketImage>(e =>
            {
                e.Property(i => i.FileName)
                    .IsRequired()
                    .HasMaxLength(255);

                e.Property(i => i.ContentType)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(i => i.ImageData)
                    .IsRequired()
                    .HasColumnType("longblob");

                e.Property(i => i.UploadedAt)
                    .IsRequired();

                e.HasOne(i => i.Ticket)
                    .WithMany(t => t.Images)
                    .HasForeignKey(i => i.TicketId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(i => i.UploadedBy)
                    .WithMany()
                    .HasForeignKey(i => i.UploadedById)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(i => new { i.TicketId, i.UploadedAt });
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

            // seulement les données de référence ici (les ids sont utilisés dans le XAML et le code)
            // employés, compagnies, clients et billets de démo : Data/DemoSeeder.cs au démarrage de l'app
            SeedTicketUrgency(modelBuilder.Entity<TicketUrgency>());
            SeedCommentType(modelBuilder.Entity<CommentType>());
            SeedRoles(modelBuilder.Entity<Role>());
            SeedDistricts(modelBuilder.Entity<District>());
            SeedConfig(modelBuilder.Entity<Config>());
            ConfigureDistrictUsers(modelBuilder);
        }

        private static void SeedTicketUrgency(EntityTypeBuilder<TicketUrgency> builder)
        {
            // ids 1-4 fixes : les couleurs des tags urgence sont basées dessus
            var urgency1 = new TicketUrgency { Id = 1, Name = "Urgent", Priority = 4, DelayInHours = 4 };
            var urgency2 = new TicketUrgency { Id = 2, Name = "Moyen", Priority = 2, DelayInHours = 24 };
            var urgency3 = new TicketUrgency { Id = 3, Name = "Élevé", Priority = 3, DelayInHours = 8 };
            var urgency4 = new TicketUrgency { Id = 4, Name = "Faible", Priority = 1, DelayInHours = 72 };
            builder.HasData(urgency1, urgency2, urgency3, urgency4);
        }

        private static void SeedConfig(EntityTypeBuilder<Config> builder)
        {
            var config = new Config { Id = 1, MaxTicketLevel = 3 };
            builder.HasData(config);
        }

        private static void SeedCommentType(EntityTypeBuilder<CommentType> builder)
        {
            // le nom "Note" est cherché par CommentTypeService.GetNoteType
            var commentType1 = new CommentType { Id = 1, Name = "Action", Color = "#00FF00" };
            var commentType2 = new CommentType { Id = 2, Name = "Note", Color = "#666666" };
            builder.HasData(commentType1, commentType2);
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

        // table de jointure User <-> District (les liens sont créés par DemoSeeder)
        private static void ConfigureDistrictUsers(ModelBuilder modelBuilder)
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
                        .HasForeignKey("UsersId"));
        }

        private static void SeedRoles(EntityTypeBuilder<Role> builder)
        {
            // ConcurrencyStamp fixe, sinon chaque migration regénère un UpdateData pour les rôles
            var admin = new Role()
            {
                Id = "1",
                Name = "admin",
                NormalizedName = "admin".ToUpper(),
                ConcurrencyStamp = "role-1",
                Permissions = Permission.ALL
            };

            var n1 = new Role()
            {
                IsTechnician = true,
                Id = "2",
                Name = "n1",
                Level = 1,
                NormalizedName = "n1".ToUpper(),
                ConcurrencyStamp = "role-2",
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.CREATE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var n2 = new Role()
            {
                IsTechnician = true,
                Id = "3",
                Name = "n2",
                Level = 2,
                NormalizedName = "n2".ToUpper(),
                ConcurrencyStamp = "role-3",
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.TAKE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var n3 = new Role()
            {
                IsTechnician = true,
                Id = "4",
                Name = "n3",
                Level = 3,
                NormalizedName = "n3".ToUpper(),
                ConcurrencyStamp = "role-4",
                Permissions = PermissionExtensions.CombinePermission(new List<Permission> { Permission.TAKE_TICKET, Permission.CREATE_CLIENT, Permission.ADD_COMMENT, Permission.ESCALATE_TICKET })
            };

            var teamLeadPermission = PermissionExtensions.CombinePermission(new List<Permission> { Permission.ASSIGN_TICKET, Permission.ESCALATE_TICKET, Permission.EDIT_TICKET });

            var teamLead1 = new Role()
            {
                Id = "5",
                Name = "Team Lead N1",
                NormalizedName = "team_lead_n1".ToUpper(),
                ConcurrencyStamp = "role-5",
                Permissions = teamLeadPermission,
                Level = 1
            };

            var teamLead2 = new Role()
            {
                Id = "6",
                Name = "Team Lead N2",
                NormalizedName = "team_lead_n2".ToUpper(),
                ConcurrencyStamp = "role-6",
                Permissions = teamLeadPermission,
                Level = 2
            };

            var teamLead3 = new Role()
            {
                Id = "7",
                Name = "Team Lead N3",
                NormalizedName = "team_lead_n3".ToUpper(),
                ConcurrencyStamp = "role-7",
                Permissions = teamLeadPermission,
                Level = 3
            };

            var display = new Role()
            {
                Id = "8",
                Name = "Display",
                NormalizedName = "display".ToUpper(),
                ConcurrencyStamp = "role-8",
                Permissions = Permission.VIEW_WALLBOARD
            };

            builder.HasData(admin, n1, n2, n3, teamLead1, teamLead2, teamLead3, display);
        }
    }
}
