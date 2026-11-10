using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class TicketStatus
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
