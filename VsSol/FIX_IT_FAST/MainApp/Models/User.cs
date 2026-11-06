using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace MainApp.Models
{
    public class User : IdentityUser
    {
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<District> Districts { get; set; } = new List<District>();
        public bool IsAdmin { get; set; } = false;

        public Role? Role { get; set; }
        public int? RoleId { get; set; }

    }
}