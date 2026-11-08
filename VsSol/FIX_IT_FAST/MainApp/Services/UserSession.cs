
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

        public string? Email => CurrentUser?.Email;

        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        // no role = technicien
        public bool IsTeamLead => CurrentUser?.Role?.Name == "Team Lead";

        // page d'accueil selon le rôle. TODO: admin Pages.Employees quand EmployeesVM done
        public string HomePage => IsAdmin || IsTeamLead ? Pages.Dashboard : Pages.Workspace;

        // Enregistrer l'utilisateur connecté
        public void Login(User user)
        {
            CurrentUser = user;
        }

        public bool HasPermission(Permission permission)
        {
            if (CurrentUser == null || CurrentUser.Role == null)
            {
                return false;
            }
            return CurrentUser.Role.Permissions.HasFlag(permission);
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
