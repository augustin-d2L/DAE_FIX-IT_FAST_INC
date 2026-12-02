
using MainApp.Models;
using MainApp.Services.navigation;

namespace MainApp.Services
{
    public class UserSession
    {
        public User? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public string? UserId => CurrentUser?.Id;

        public string? UserName => CurrentUser?.UserName;

        public ICollection<int> UserDistrictIds => CurrentUser?.Districts?.Select(d => d.Id).ToList() ?? [];

        public string? Email => CurrentUser?.Email;

        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        public int? UserLevel => CurrentUser?.GetUserLevel();

        public string HomePage => GetHomePageForRole();

        public bool IsWallboardOnly => HasPermission(Permission.VIEW_WALLBOARD) && !HasPermission(Permission.ALL);

        // Enregistrer l'utilisateur connecté
        public void Login(User user)
        {
            CurrentUser = user;
        }
        public void RefreshRolePermissions(
    string roleId, Permission permissions)
        {
            if (CurrentUser?.Role == null)
                return;

            if (CurrentUser.Role.Id == roleId)
            {
                CurrentUser.Role.Permissions = permissions;
            }
        }
        public bool HasPermission(Permission permission)
        {
            if (CurrentUser == null)
            {
                return false;
            }
            return CurrentUser.HasPermission(permission);
        }

        public void Logout()
        {
            CurrentUser = null;
        }

       

        private string GetHomePageForRole()
        {

            if (CurrentUser == null || CurrentUser.Role == null)
            {
                return Pages.Workspace;
            }
            if (CurrentUser.HasPermission(Permission.ALL))
            {
                return Pages.Employees;
            }
            else if (IsWallboardOnly)
            {
                return Pages.Wallboard;
            }
            else if (CurrentUser.HasPermission(Permission.ASSIGN_TICKET))
            {
                return Pages.TeamDashboard;
            }
            return Pages.Workspace;
        }
    }
}
