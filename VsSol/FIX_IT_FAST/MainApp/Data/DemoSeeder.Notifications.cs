using MainApp.Models;
using MainApp.Models.Enums;

namespace MainApp.Data.Context
{
    // une notif de chaque type sur les comptes de démo, pour showcase
    public partial class DemoSeeder
    {
        // ids des comptes de démo (voir DemoSeeder.Data.cs)
        private const string AdminId = "1";
        private const string N1Id = "2";
        private const string N2Id = "3";
        private const string N3Id = "4";
        private const string Lead2Id = "6";

        public static void SeedDemoNotifications(AppDbContext db)
        {
            // deja la, ou deja lues (donc dans DismissedNotifications)
            if (db.Notifications.Any(n => n.DedupKey != null && n.DedupKey.StartsWith("demo:"))
                || db.DismissedNotifications.Any(d => d.DedupKey.StartsWith("demo:")))
                return;

            if (!db.Users.Any(u => u.Id == AdminId))
                return;

            // tickets encore ouverts, sinon "bloqué" pointe sur un ticket résolu
            var tickets = db.Tickets
                .Where(t => t.TicketStatus == TicketStatus.OPEN || t.TicketStatus == TicketStatus.IN_PROGRESS)
                .OrderByDescending(t => t.Id)
                .Select(t => t.Id)
                .Take(6)
                .ToList();

            if (tickets.Count < 6)
                return;

            var inactive = db.Users.Where(u => u.Id == "15").Select(u => u.UserName).FirstOrDefault() ?? "tech15";

            var demo = new List<Notification>
            {
                New(N1Id, NotificationType.TICKET_SENT_BACK, $"Le ticket #{tickets[0]} vous a été renvoyé.", 5),
                New(N1Id, NotificationType.DELAY_BREACHED, $"Le ticket #{tickets[1]} a dépassé son délai de 4 h.", 30),
                New(N2Id, NotificationType.NEW_IN_POOL, $"Nouveau ticket #{tickets[2]} dans votre pool.", 2),
                New(N2Id, NotificationType.TICKET_SENT_BACK, $"Le ticket #{tickets[3]} vous a été renvoyé.", 60),
                New(N3Id, NotificationType.NEW_IN_POOL, $"Nouveau ticket #{tickets[4]} dans votre pool.", 15),
                New(Lead2Id, NotificationType.PING_PONG, $"Le ticket #{tickets[5]} a changé de niveau 4 fois en 48 h.", 8),
                New(Lead2Id, NotificationType.STUCK, $"Le ticket #{tickets[3]} n'a pas bougé depuis plus de 24 h.", 25),
                New(AdminId, NotificationType.STAT_ANOMALY, "Journée inhabituelle hier : 30 tickets créés (normalement environ 13.9).", 120),
                New(AdminId, NotificationType.INACTIVE_ACCOUNT, $"{inactive} ne s'est pas connecté depuis 17 jours.", 200)
            };

            // demo:1, demo:2... pour savoir qu'elles sont deja faites
            for (int i = 0; i < demo.Count; i++)
                demo[i].DedupKey = $"demo:{i + 1}";

            db.Notifications.AddRange(demo.Where(n => db.Users.Any(u => u.Id == n.UserId)));
            db.SaveChanges();
        }

        private static Notification New(string userId, NotificationType type, string message, int minutesAgo)
        {
            return new Notification { UserId = userId, Type = type, Message = message, CreatedAt = DateTime.Now.AddMinutes(-minutesAgo) };
        }
    }
}
