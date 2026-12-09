using System;

namespace MainApp.Models
{
    public class TicketHistoryDisplay
    {
        public DateTime ChangedAt { get; set; }

        public string ModifiedBy { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;
    }
}