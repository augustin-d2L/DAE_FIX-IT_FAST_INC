namespace MainApp.Models
{
    // mark read notifs pour pas reping a chaque scan
    public class DismissedNotification
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        public string DedupKey { get; set; } = string.Empty;
    }
}
