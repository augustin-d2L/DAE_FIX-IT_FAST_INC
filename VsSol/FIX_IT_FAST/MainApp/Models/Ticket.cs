using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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

        public int TicketStatusId { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public int TicketUrgencyId { get; set; }
        public TicketUrgency TicketUrgency { get; set; }

        public int? DistrictId { get; set; }
        public District? District { get; set; }

        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

    }
}
