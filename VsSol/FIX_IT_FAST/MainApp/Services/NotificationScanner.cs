using MainApp.Constants;
using MainApp.Data.Context;
using MainApp.Helpers;
using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    /// <summary>
    /// time based notifs, runs user side (notif ping timer)
    /// </summary>
    /// <param name="context"></param>
    public class NotificationScanner(AppDbContext context)
    {
        private IQueryable<Ticket> OpenTickets => context.Tickets.AsNoTracking()
            .Include(t => t.TicketUrgency)
            .Where(t => t.TicketStatus != TicketStatus.RESOLVED && t.TicketStatus != TicketStatus.CLOSED);

        public async Task ScanAsync(User user)
        {
            var found = new List<Notification>();

            if (user.HasPermission(Permission.ALL))
            {
                found.AddRange(await ScanInactiveAsync(user.Id));
                found.AddRange(await ScanStatsAsync(user.Id));
            }
            else if (user.Role?.IsTechnician == true)
            {
                found.AddRange(await ScanLateAsync(user.Id));
            }
            else if (user.HasPermission(Permission.ASSIGN_TICKET) && user.Role?.Level != null)
            {
                found.AddRange(await ScanPingPongAsync(user.Id, user.Role.Level.Value));
                found.AddRange(await ScanStuckAsync(user.Id, user.Role.Level.Value));
            }

            await SaveNewAsync(user.Id, found);
        }

        // garde juste celles qui sont pas deja la ou deja lues
        private async Task SaveNewAsync(string userId, List<Notification> found)
        {
            if (found.Count == 0)
                return;

            var keys = found.Select(n => n.DedupKey!).ToList();

            var known = await context.Notifications
                .Where(n => n.UserId == userId && keys.Contains(n.DedupKey!))
                .Select(n => n.DedupKey!)
                .ToListAsync();

            known.AddRange(await context.DismissedNotifications
                .Where(d => d.UserId == userId && keys.Contains(d.DedupKey))
                .Select(d => d.DedupKey)
                .ToListAsync());

            var toAdd = found.Where(n => !known.Contains(n.DedupKey!)).ToList();
            if (toAdd.Count == 0)
                return;

            context.Notifications.AddRange(toAdd);
            await context.SaveChangesAsync();
        }

        private static Notification New(string userId, NotificationType type, string message, string key)
        {
            return new Notification { UserId = userId, Type = type, Message = message, DedupKey = key };
        }

        #region Tech

        private async Task<List<Notification>> ScanLateAsync(string userId)
        {
            var mine = await OpenTickets.Where(t => t.AssignedToId == userId).ToListAsync();

            // delai 0 = pas de délai pour cette urgence
            return mine
                .Where(t => t.TicketUrgency.DelayInHours > 0 && t.IsLate())
                .Select(t => New(userId, NotificationType.DELAY_BREACHED,
                    $"Le ticket #{t.Id} a dépassé son délai de {t.TicketUrgency.DelayInHours} h.", $"late:{t.Id}"))
                .ToList();
        }

        #endregion

        #region Team lead

        // ticket qui monte et descend trop souvent
        private async Task<List<Notification>> ScanPingPongAsync(string userId, int level)
        {
            var since = DateTime.UtcNow.AddHours(-NotificationConfig.PingPongHours); // history est en UTC
            var ids = await OpenTickets.Where(t => t.Level == level).Select(t => t.Id).ToListAsync();

            var moves = await context.TicketHistories.AsNoTracking()
                .Where(h => h.FieldName == nameof(Ticket.Level) && h.ChangedAt >= since && ids.Contains(h.TicketId))
                .GroupBy(h => h.TicketId)
                .Select(g => new { TicketId = g.Key, Count = g.Count() })
                .ToListAsync();

            return moves
                .Where(m => m.Count >= NotificationConfig.PingPongMoves)
                .Select(m => New(userId, NotificationType.PING_PONG,
                    $"Le ticket #{m.TicketId} a changé de niveau {m.Count} fois en {NotificationConfig.PingPongHours} h.", $"pingpong:{m.TicketId}:{DateTime.Today:yyyyMMdd}"))
                .ToList();
        }

        // en cours mais aucun changement ni commentaire depuis 24h
        private async Task<List<Notification>> ScanStuckAsync(string userId, int level)
        {
            var since = DateTime.Now.AddHours(-NotificationConfig.StuckHours);
            var sinceUtc = since.ToUniversalTime();

            var stuck = await OpenTickets
                .Where(t => t.Level == level
                         && t.TicketStatus == TicketStatus.IN_PROGRESS
                         && t.AssignedToId != null
                         && t.CreatedAt < since
                         && !context.TicketHistories.Any(h => h.TicketId == t.Id && h.ChangedAt >= sinceUtc)
                         && !context.Comments.Any(c => c.TicketId == t.Id && c.PostedAt >= since))
                .Select(t => t.Id)
                .ToListAsync();

            // 1 par jour max, si il est encore bloqué demain ça revient
            return stuck
                .Select(id => New(userId, NotificationType.STUCK,
                    $"Le ticket #{id} n'a pas bougé depuis plus de {NotificationConfig.StuckHours} h.", $"stuck:{id}:{DateTime.Today:yyyyMMdd}"))
                .ToList();
        }

        #endregion

        #region Admin

        private async Task<List<Notification>> ScanInactiveAsync(string userId)
        {
            var limit = DateTime.Now.AddDays(-NotificationConfig.InactiveDays);

            // LastLoginAt null = jamais connecté depuis l'ajout de la colonne, on sait pas
            var users = await context.Users.AsNoTracking()
                .Include(u => u.Role)
                .Where(u => !u.IsAdmin && u.LastLoginAt != null && u.LastLoginAt < limit)
                .ToListAsync();

            // compte affichage exclu, il reste toujours connecté sur l'écran du call center
            return users
                .Where(u => u.Role?.Permissions != Permission.VIEW_WALLBOARD)
                .Select(u => New(userId, NotificationType.INACTIVE_ACCOUNT,
                    $"{u.UserName} ne s'est pas connecté depuis {(int)(DateTime.Now - u.LastLoginAt!.Value).TotalDays} jours.", $"inactive:{u.Id}:{u.LastLoginAt:yyyyMMdd}"))
                .ToList();
        }

        // hier vs la moyenne des 30 jours d'avant
        private async Task<List<Notification>> ScanStatsAsync(string userId)
        {
            var yesterday = DateTime.Today.AddDays(-1);
            var from = yesterday.AddDays(-NotificationConfig.StatsDays);

            var tickets = await context.Tickets.AsNoTracking()
                .Where(t => t.CreatedAt >= from || t.ResolvedAt >= from)
                .Select(t => new { t.CreatedAt, t.ResolvedAt })
                .ToListAsync();

            var created = tickets.Select(t => t.CreatedAt).ToList();
            var resolved = tickets.Where(t => t.ResolvedAt != null).Select(t => t.ResolvedAt!.Value).ToList();

            var result = new List<Notification>();
            AddIfUnusual(result, userId, "tickets créés", created, yesterday);
            AddIfUnusual(result, userId, "tickets résolus", resolved, yesterday);
            return result;
        }

        private static void AddIfUnusual(List<Notification> result, string userId, string name, List<DateTime> dates, DateTime yesterday)
        {
            // semaine vs fin de semaine, sinon chaque lundi sonne (le dimanche est toujours plus tranquille)
            var days = Enumerable.Range(1, NotificationConfig.StatsDays)
                .Select(i => yesterday.AddDays(-i))
                .Where(d => IsWeekend(d) == IsWeekend(yesterday))
                .ToList();

            var count = dates.Count(d => d.Date == yesterday);
            var average = dates.Count(d => days.Contains(d.Date)) / (double)days.Count;

            // trop peu de tickets pour comparer
            if (average < 1)
                return;

            if (count >= average * NotificationConfig.StatsRatio || count <= average / NotificationConfig.StatsRatio)
            {
                result.Add(New(userId, NotificationType.STAT_ANOMALY,
                    $"Journée inhabituelle hier : {count} {name} (normalement environ {average:0.#}).", $"stat:{name}:{yesterday:yyyyMMdd}"));
            }
        }

        private static bool IsWeekend(DateTime day) =>
            day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday;

        #endregion
    }
}
