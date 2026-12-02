using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    // read only. AsNoTracking partout sinon le context (vit toute l'app) retourne des vieilles valeurs au wallboard
    public class StatsService(AppDbContext context) : IStatsService
    {
        public IReadOnlyList<Ticket> GetTickets() =>
            context.Tickets.AsNoTracking()
                .Include(t => t.TicketUrgency)
                .Include(t => t.District)
                .Include(t => t.Client).ThenInclude(c => c.Company)
                .Include(t => t.AssignedTo).ThenInclude(u => u!.Role)
                .ToList();

        public IReadOnlyList<User> GetTechnicians() =>
            context.Users.AsNoTracking()
                .Include(u => u.Role)
                .Where(u => u.Role != null && u.Role.IsTechnician)
                .OrderBy(u => u.UserName)
                .ToList();

        public User? GetUser(string userId) =>
            context.Users.AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.Districts)
                .FirstOrDefault(u => u.Id == userId);

        public IReadOnlyDictionary<string, string> GetUserNames() =>
            context.Users.AsNoTracking().ToDictionary(u => u.Id, u => u.UserName ?? u.Id);

        public IReadOnlyList<TicketHistory> GetLevelChanges() =>
            context.TicketHistories.AsNoTracking()
                .Where(h => h.FieldName == nameof(Ticket.Level))
                .ToList();

        public IReadOnlyList<TicketHistory> GetUserHistory(string userId, int max) =>
            context.TicketHistories.AsNoTracking()
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.ChangedAt)
                .Take(max)
                .ToList();

        public IReadOnlyList<Comment> GetUserComments(string userId, int max) =>
            context.Comments.AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.PostedAt)
                .Take(max)
                .ToList();
    }
}
