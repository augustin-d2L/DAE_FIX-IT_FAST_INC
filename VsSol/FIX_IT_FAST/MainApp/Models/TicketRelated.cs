using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class TicketRelated
    {
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }
        public int TicketLinkId { get; set; }
        public Ticket TicketLink { get; set; }
    }
}
