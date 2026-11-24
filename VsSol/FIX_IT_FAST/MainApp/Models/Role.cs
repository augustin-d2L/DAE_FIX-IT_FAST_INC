
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MainApp.Models
{
    public class Role : IdentityRole
    {

        public Permission Permissions { get; set; }

        public List<User> Users { get; set; } = [];

        public int? Level { get; set; }
        public bool IsTechnician { get; set; } = false;

        public bool HasPermission(Permission permission) => PermissionExtensions.HasPermission(Permissions, permission);
    }
}
