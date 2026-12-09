using System;

namespace MainApp.Models
{
    public class TicketImage
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public Ticket Ticket { get; set; } = null!;

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public byte[] ImageData { get; set; } = Array.Empty<byte>();

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public string UploadedById { get; set; } = string.Empty;

        public User UploadedBy { get; set; } = null!;
    }
}