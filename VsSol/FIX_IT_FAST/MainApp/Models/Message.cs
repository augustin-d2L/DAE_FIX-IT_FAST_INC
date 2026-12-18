using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MainApp.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

        //link to the user who sent the message
        public string SenderId { get; set; }
        public User Sender { get; set; }

        public Message()
        {
                    
        }

        public Message(string Title, string Content, string SenderId)
        {
            this.Title = Title.Trim();
            this.Content = Content.Trim();
            this.SenderId = SenderId;

            this.CreatedAt = DateTime.Now;
            this.IsRead = false;
        }
    }
}