using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class TicketUrgency
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int Priority { get; set; }

        public int DelayInHours { get; set; }

        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
