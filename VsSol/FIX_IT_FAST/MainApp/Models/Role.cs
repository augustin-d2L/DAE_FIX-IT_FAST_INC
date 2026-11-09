
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MainApp.Models
{
    public class Role : IdentityRole
    {
        public string Name { get; set; } = string.Empty;

        public Permission Permissions { get; set; }

        public List<User> Users { get; set; } = [];

    }
}
