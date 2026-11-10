using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();

    }
}
