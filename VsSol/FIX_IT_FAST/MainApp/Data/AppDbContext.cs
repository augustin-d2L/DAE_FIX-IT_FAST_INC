using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketUrgency> TicketUrgencies { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var Urgency1 = new TicketUrgency { Id = 1, Name = "Urgent" };
            var Urgency2 = new TicketUrgency { Id = 2, Name = "Moyen" };
            var Urgency3 = new TicketUrgency { Id = 3, Name = "Eleve" };
            var Urgency4 = new TicketUrgency { Id = 4, Name = "Faible" };

            var Status1 = new TicketStatus { Id = 1, Name = "Ouvert" };
            var Status2 = new TicketStatus { Id = 2, Name = "En attente" };
            var Status3 = new TicketStatus { Id = 3, Name = "Resolu" };
            var Status4 = new TicketStatus { Id = 4, Name = "Ferme" };


            modelBuilder.Entity<TicketStatus>().HasData(Status1, Status2, Status3, Status4);
            modelBuilder.Entity<TicketUrgency>().HasData(Urgency1, Urgency2, Urgency3, Urgency4);
        }
    }
}
