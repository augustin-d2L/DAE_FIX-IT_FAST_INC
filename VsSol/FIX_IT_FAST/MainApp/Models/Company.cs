using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public IEnumerable<Client> Clients { get; set; } = new List<Client>();
        public IEnumerable<CompanyDomain> Domains { get; set; } = new List<CompanyDomain>();
    }
}
