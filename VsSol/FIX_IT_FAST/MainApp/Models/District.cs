using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class District
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();
        public IEnumerable<User> Users { get; set; } = new List<User>();
    }
}
