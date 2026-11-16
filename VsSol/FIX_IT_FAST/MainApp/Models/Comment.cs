using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime PostedAt { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }

        public bool IsUseful { get; set; } = false;

        public int CommentTypeId { get; set; }
        public CommentType CommentType { get; set; }

        public Comment()
        {
        }

        public Comment(string content, int ticketId, string userId, int commentTypeId)
        {
            Content = content;
            TicketId = ticketId;
            UserId = userId;
            CommentTypeId = commentTypeId;

            PostedAt = DateTime.Now;
            IsUseful = false;
        }
    }
}
