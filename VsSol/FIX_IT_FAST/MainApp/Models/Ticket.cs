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

        public int ClientId { get; set; }
        public Client client { get; set; }

        
    }
}
