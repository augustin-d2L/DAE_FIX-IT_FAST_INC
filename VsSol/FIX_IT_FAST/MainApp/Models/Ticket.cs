using MainApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Level { get; set; }
        public bool IsEdited { get; set; }


        public int ClientId { get; set; }
        public Client Client { get; set; }

        public TicketStatus TicketStatus { get; set; } = TicketStatus.OPEN;
        public int TicketUrgencyId { get; set; }
        public TicketUrgency TicketUrgency { get; set; }

        public int DistrictId { get; set; }
        public District District { get; set; }

        public string? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }

        public IEnumerable<Comment> Comments { get; set; } = new List<Comment>();

        public string? CreatedById { get; set; }
        public User? CreatedBy { get; set; }

        public int? TicketRefereeId { get; set; }
        public TicketReferee? TicketReferee { get; set; }
    }
}
