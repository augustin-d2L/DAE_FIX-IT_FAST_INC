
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

        public int? UserLevel => CurrentUser?.GetUserLevel();

        public string HomePage => GetHomePageForRole();

        // Enregistrer l'utilisateur connecté
        public void Login(User user)
        {
            CurrentUser = user;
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

            switch (CurrentUser.Role.Name)
            {
                case "Admin":
                    return Pages.Dashboard;
                //return Pages.Employees; // TODO quqnd on aura la page des employés
                case "Team Lead":
                    return Pages.Dashboard;
                default:
                    return Pages.Workspace;
            }
        }
    }
}
