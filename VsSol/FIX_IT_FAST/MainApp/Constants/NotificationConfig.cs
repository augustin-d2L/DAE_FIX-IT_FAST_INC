namespace MainApp.Constants
{
    public static class NotificationConfig
    {
        public const int RefreshSeconds = 60;
        public const int MaxShown = 50;

        // team lead
        public const int PingPongMoves = 3;
        public const int PingPongHours = 48;
        public const int StuckHours = 24;

        // admin
        public const int InactiveDays = 14;
        public const int StatsDays = 30;
        public const double StatsRatio = 2; // 2x plus ou 2x moins que habtiuellemtn

        //TODO: page admin pour changer ça ?
    }
}
