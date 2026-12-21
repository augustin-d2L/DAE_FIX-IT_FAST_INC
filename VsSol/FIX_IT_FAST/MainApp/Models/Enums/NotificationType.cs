namespace MainApp.Models.Enums
{
    public enum NotificationType
    {
        // tech
        TICKET_SENT_BACK,
        NEW_IN_POOL,
        DELAY_BREACHED,

        // team lead
        PING_PONG,
        STUCK,

        // admin
        STAT_ANOMALY,
        INACTIVE_ACCOUNT
    }
}
