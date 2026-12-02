using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MainApp.Models;
using MainApp.Models.Enums;
using SkiaSharp;

namespace MainApp.Helpers
{
    public static class StatsHelper
    {
        #region Tickets

        public static bool IsOpen(this Ticket ticket) =>
            ticket.TicketStatus is TicketStatus.OPEN or TicketStatus.IN_PROGRESS;

        public static double? ResolutionHours(this Ticket ticket) =>
            ticket.ResolvedAt == null ? null : (ticket.ResolvedAt.Value - ticket.CreatedAt).TotalHours;

        // ouvert pis plus vieux que le délai de son urgence
        public static bool IsLate(this Ticket ticket) =>
            ticket.IsOpen() && (DateTime.Now - ticket.CreatedAt).TotalHours > ticket.TicketUrgency.DelayInHours;

        public static bool IsOnTime(this Ticket ticket) =>
            ticket.ResolutionHours() <= ticket.TicketUrgency.DelayInHours;

        public static string AvgResolution(this IEnumerable<Ticket> tickets)
        {
            var hours = tickets.Select(t => t.ResolutionHours()).OfType<double>().ToList();
            return hours.Count == 0 ? "—" : FormatHours(hours.Average());
        }

        #endregion

        #region History

        // history est en UTC, le reste de l'app en heure locale
        public static DateTime LocalDate(this TicketHistory history) =>
            DateTime.SpecifyKind(history.ChangedAt, DateTimeKind.Utc).ToLocalTime();

        // > 0 escaladé, < 0 renvoyé
        public static int LevelDelta(this TicketHistory history) =>
            int.TryParse(history.NewValue, out var newLevel) && int.TryParse(history.OldValue, out var oldLevel)
                ? newLevel - oldLevel
                : 0;

        #endregion

        #region Format

        public static string FormatHours(double hours) =>
            hours < 1 ? $"{hours * 60:0} min" : $"{hours:0.#} h";

        public static string Percent(int part, int total) =>
            total == 0 ? "—" : $"{part * 100 / total} %";

        public static List<DateTime> Days(DateTime from, DateTime to)
        {
            var days = new List<DateTime>();
            for (var day = from.Date; day <= to.Date; day = day.AddDays(1))
                days.Add(day);
            return days;
        }

        #endregion

        #region Chart axes

        public static Axis[] LabelAxis(string[] labels, double textSize = 12) =>
        [
            new Axis
            {
                Labels = labels,
                MinStep = 1,
                TextSize = textSize,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#6A6E64"))
            }
        ];

        public static Axis[] ValueAxis(double textSize = 12) =>
        [
            new Axis
            {
                MinLimit = 0,
                TextSize = textSize,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#6A6E64")),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#E1DFD8"))
            }
        ];

        public static Axis[] HiddenAxis() =>
        [
            new Axis { IsVisible = false, MinLimit = 0 }
        ];

        #endregion
    }
}
