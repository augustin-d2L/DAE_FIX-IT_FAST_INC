using System;

namespace MainApp.Models
{
    public class TicketHistory
    {
        public int Id { get; set; }

        public Guid? ActionId { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        public DateTime ChangedAt { get; set; }

        public string FieldName { get; set; } = string.Empty;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }
    }
}