
using MainApp.Models;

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

        // Déconnecter l'utilisateur
        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
