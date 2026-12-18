using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace MainApp.Models
{
    public class User : IdentityUser
    {
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<District> Districts { get; set; } = new List<District>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();

        public bool IsAdmin { get; set; } = false;

        public Role? Role { get; set; }
        public string? RoleId { get; set; }

        public bool HasPermission(Permission permission)
        {
            if (IsAdmin)
            {
                return true;
            }
            if (Role == null)
            {
                return false;
            }
            return Role.HasPermission(permission);
        }

        public int? GetUserLevel()
        {
            if (Role == null)
            {
                return null;
            }
            return Role.Level;
        }

    }
}