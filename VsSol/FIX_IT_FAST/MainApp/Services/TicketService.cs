using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    public class TicketService(AppDbContext context) : ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets() =>
             context.Tickets
                 .Include(t => t.Client)
                 .Include(t => t.TicketStatus)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .ToList();

        public IReadOnlyList<Ticket> GetAllTicketsByLevel(int level) =>
             context.Tickets.Where(t => t.Level == level)
                 .Include(t => t.Client)
                 .Include(t => t.TicketStatus)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .ToList();

        public Ticket? GetTicketById(int id) =>
             context.Tickets
                 .Include(t => t.Client)
                 .Include(t => t.TicketStatus)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .FirstOrDefault(t => t.Id == id);

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            context.Tickets.Add(ticket);
            await context.SaveChangesAsync();
            return ticket.Id;
        }
    }
}
