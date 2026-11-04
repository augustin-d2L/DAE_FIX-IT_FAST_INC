using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MainApp.Data.Context
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketUrgency> TicketUrgencies { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<District> District { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var urgency1 = new TicketUrgency { Id = 1, Name = "Urgent" };
            var urgency2 = new TicketUrgency { Id = 2, Name = "Moyen" };
            var urgency3 = new TicketUrgency { Id = 3, Name = "Eleve" };
            var urgency4 = new TicketUrgency { Id = 4, Name = "Faible" };

            var status1 = new TicketStatus { Id = 1, Name = "Ouvert" };
            var status2 = new TicketStatus { Id = 2, Name = "En attente" };
            var status3 = new TicketStatus { Id = 3, Name = "Resolu" };
            var status4 = new TicketStatus { Id = 4, Name = "Ferme" };

            var companyDomain = new CompanyDomain
            {
                Id = 1,
                Domain = "test.test",
                CompanyId = 1
            };
            var companyTest = new Company
            {
                Id = 1,
                Name = "Entreprise test",
                Address = "123 rue de test",
            };

            var clientTest = new
            {
                Id = 1,
                Name = "Test Client",
                CompanyId = 1
            };

            modelBuilder.Entity<CompanyDomain>().HasData(companyDomain);
            modelBuilder.Entity<Company>().HasData(companyTest);
            modelBuilder.Entity<Client>().HasData(clientTest);

            modelBuilder.Entity<TicketStatus>().HasData(status1, status2, status3, status4);
            modelBuilder.Entity<TicketUrgency>().HasData(urgency1, urgency2, urgency3, urgency4);
            SeedUsers(modelBuilder.Entity<User>());
        }

        private void SeedUsers(EntityTypeBuilder<User> builder)
        {
            var admin = new User
            {
                Id = "1",
                UserName = "Admin",
                NormalizedUserName = "ADMIN",
                Email = "adminfixit@fix.it",
                NormalizedEmail = "ADMINFIXIT@FIX.IT",
                EmailConfirmed = true,
                IsAdmin = true,
                PasswordHash = "AQAAAAIAAYagAAAAED9S05tu8JIlO83N0IDbBFmCI+/Vgj+fIBAMCqdVH6MexZQUP76oPs3pHIbIysl2nw==",
                SecurityStamp = "8dcceba4-3717-40c2-bb4a-4c57c8580558",
                ConcurrencyStamp = "f6c536e1-f26d-41f7-bfdd-a50bec199c02"
            };
            builder.HasData(admin);

        }
    }
}
