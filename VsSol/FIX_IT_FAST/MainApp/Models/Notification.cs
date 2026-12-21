using MainApp.Models.Enums;

namespace MainApp.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        public NotificationType Type { get; set; }

        public string Message { get; set; } = string.Empty;

        // scans only : empeche de recréer la meme notif a chaque minute. null pour events
        public string? DedupKey { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
