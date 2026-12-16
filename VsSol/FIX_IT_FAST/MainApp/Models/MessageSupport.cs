using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class MessageSupport
    {
        public int Id { get; set; }
        public string Object { get; set; }
        public string Message { get; set; }
        public string FromUserId { get; set; }

        public User FromUser { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
