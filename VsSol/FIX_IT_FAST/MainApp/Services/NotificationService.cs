using MainApp.Constants;
using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    public class NotificationService(AppDbContext context) : INotificationService
    {
        public async Task<List<Notification>> GetForUserAsync(string userId)
        {
            return await context.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(NotificationConfig.MaxShown)
                .ToListAsync();
        }

        // lu = supprimé. keep ids pour pas faire réapparaitres celles qui sactualise a chauqe scan
        public async Task DeleteAllAsync(string userId)
        {
            var keys = await context.Notifications.AsNoTracking()
                .Where(n => n.UserId == userId && n.DedupKey != null
                         && !context.DismissedNotifications.Any(d => d.UserId == userId && d.DedupKey == n.DedupKey))
                .Select(n => n.DedupKey!)
                .ToListAsync();

            foreach (var key in keys)
                context.DismissedNotifications.Add(new DismissedNotification { UserId = userId, DedupKey = key });

            await context.SaveChangesAsync();

            await context.Notifications
                .Where(n => n.UserId == userId)
                .ExecuteDeleteAsync();
        }

        #region Events (appelés par TicketService.EscalateTicket)

        // TicketService a déja remis le ticket a celui qui l'avait escaladé
        public List<Notification> SentBack(Ticket ticket)
        {
            if (ticket.AssignedToId == null)
                return [];

            return [new Notification
            {
                UserId = ticket.AssignedToId,
                Type = NotificationType.TICKET_SENT_BACK,
                Message = $"Le ticket #{ticket.Id} vous a été renvoyé."
            }];
        }

        // tous les techs qui voient ce pool (meme filtre que GetPoolTickets)
        public List<Notification> NewInPool(Ticket ticket)
        {
            var techs = context.Users.AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.Districts)
                .Where(u => u.Role != null && u.Role.IsTechnician && u.Role.Level == ticket.Level)
                .ToList();

            return techs
                .Where(u => u.HasPermission(Permission.TAKE_TICKET)
                         && (ticket.Level != 2 || ticket.DistrictId == null || u.Districts.Any(d => d.Id == ticket.DistrictId)))
                .Select(u => new Notification
                {
                    UserId = u.Id,
                    Type = NotificationType.NEW_IN_POOL,
                    Message = $"Nouveau ticket #{ticket.Id} dans votre pool."
                })
                .ToList();
        }

        #endregion
    }
}
