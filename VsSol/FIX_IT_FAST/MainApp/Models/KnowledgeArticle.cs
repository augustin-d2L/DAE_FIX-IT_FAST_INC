using System;

namespace MainApp.Models
{
    public class KnowledgeArticle
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Problem { get; set; } = string.Empty;

        public string Solution { get; set; } = string.Empty;

        public string Keywords { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }

        public KnowledgeCategory Category { get; set; } = null!;

        public string CreatedById { get; set; } = string.Empty;

        public User CreatedBy { get; set; } = null!;

        public int? SourceTicketId { get; set; }

        public Ticket? SourceTicket { get; set; }
    }
}
