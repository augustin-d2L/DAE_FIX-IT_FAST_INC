using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class TicketReferee
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        public string LevelOneUserId { get; set; }
        public User LevelOneUser { get; set; }

        public string LevelTwoUserId { get; set; }
        public User LevelTwoUser { get; set; }

        public string LevelThreeUserId { get; set; }
        public User LevelThreeUser { get; set; }

        public DateTime ReferredAt { get; set; }

        public List<Ticket> RelatedTickets = new List<Ticket>();


    }
}
