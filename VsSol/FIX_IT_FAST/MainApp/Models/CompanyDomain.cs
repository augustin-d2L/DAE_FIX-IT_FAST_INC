using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Models
{
    public class CompanyDomain 
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
