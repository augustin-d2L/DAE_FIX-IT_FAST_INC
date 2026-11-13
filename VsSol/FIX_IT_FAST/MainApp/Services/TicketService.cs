using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    public class TicketService(AppDbContext context) : ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets() =>
             context.Tickets.Where(t => t.TicketStatus != Models.Enums.TicketStatus.CLOSED) // todo ticket resolved ???
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .OrderBy(t => t.User == null ? 0 : 1)
                 .ThenBy(t => t.TicketUrgency)
                 .ThenBy(t => t.CreatedAt)
                 .ToList();

        public IReadOnlyList<Ticket> GetLevelTickets(int level) =>
             context.Tickets.Where(t => t.Level == level && t.TicketStatus != Models.Enums.TicketStatus.CLOSED) // todo ticket resolved ???
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .OrderBy(t => t.User == null ? 0 : 1)
                 .ThenBy(t => t.TicketUrgency)
                 .ThenBy(t => t.CreatedAt)
                 .ToList();

        /// <summary>
        /// Filtre les tickets ouverts selon le niveau et le district
        /// </summary>
        /// <param name="level">Niveau de l'équipe</param>
        /// <param name="districts">Départements des tickets</param>
        /// <returns></returns>
        public IReadOnlyList<Ticket> GetPoolTickets(int level, IEnumerable<string> districts) =>
             context.Tickets.Where(t => t.Level == level && t.UserId == null && t.TicketStatus != Models.Enums.TicketStatus.CLOSED && t.TicketStatus != Models.Enums.TicketStatus.RESOLVED && districts.Contains(t.District.Name))
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .OrderBy(t => t.User == null ? 0 : 1)
                 .ThenBy(t => t.TicketUrgency)
                 .ThenBy(t => t.CreatedAt)
                 .ToList();

        public Ticket? GetTicketById(int id) =>
             context.Tickets
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .FirstOrDefault(t => t.Id == id);

        public IReadOnlyList<Ticket> GetUserTickets(string userId) =>
                context.Tickets
                    .Where(t => t.UserId == userId && t.TicketStatus != Models.Enums.TicketStatus.CLOSED)
                    .Include(t => t.Client)
                    .Include(t => t.TicketUrgency)
                    .Include(t => t.District)
                    .Include(t => t.User)
                    .OrderBy(t => t.TicketUrgency)
                    .ThenBy(t => t.CreatedAt)
                    .ToList();

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            context.Tickets.Add(ticket);
            await context.SaveChangesAsync(); // todo try catch
            return ticket.Id;
        }
    }
}
