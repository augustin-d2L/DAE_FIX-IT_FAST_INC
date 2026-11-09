
using MainApp.Constants;
using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class EmployeeService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public EmployeeService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        /// <summary>
        /// Liste de tous les employés pour le tableau admin (rôle + districts déjà en texte).
        /// </summary>
        public IReadOnlyList<EmployeeListItem> GetAllEmployees()
        {
            // rôles Identity (AspNetUserRoles) en une seule query, pas un GetRolesAsync par user
            var rolesByUser = (
                    from ur in _context.UserRoles
                    join r in _context.Roles on ur.RoleId equals r.Id
                    select new { ur.UserId, r.Name })
                .AsNoTracking()
                .ToList()
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.Name)));

            return _userManager.Users
                .Include(u => u.Districts)
                .AsNoTracking()
                .OrderBy(u => u.UserName)
                .ToList()
                .Select(u => new EmployeeListItem(
                    u.Id,
                    u.UserName ?? string.Empty,
                    u.Email ?? string.Empty,
                    rolesByUser.TryGetValue(u.Id, out var roles) ? roles
                        : u.IsAdmin ? AppRoles.Admin : "—",
                    u.Districts.Any() ? string.Join(", ", u.Districts.Select(d => d.Name)) : "—"))
                .ToList();
        }

        /// <summary>
        /// Reset le mot de passe d'un employé (admin seulement), sans connaître l'ancien.
        /// </summary>
        public async Task<IdentityResult> ResetPasswordAsync(string userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                return Error("Le mot de passe est obligatoire.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Error("Employé introuvable.");

            // token généré pis consommé direct, c'est l'admin qui reset
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return await _userManager.ResetPasswordAsync(user, token, newPassword);
        }

        public async Task<IdentityResult> CreateEmployeeAsync(
            string username,
            string email,
            string password,
            string selectedRole,
            string? phoneNumber = null)
        {
            // 1. Vérifier les champs obligatoires
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(selectedRole))
            {
                return Error(
                    "Tous les champs obligatoires doivent être remplis.");
            }

            username = username.Trim();
            email = email.Trim();

            // 2. Vérifier le rôle sélectionné
            if (!AppRoles.All.Contains(selectedRole))
            {
                return Error("Le rôle sélectionné est invalide.");
            }

            if (!await _roleManager.RoleExistsAsync(selectedRole))
            {
                return Error("Le rôle sélectionné n'existe pas.");
            }

            // 3. Vérifier les doublons
            if (await _userManager.FindByNameAsync(username) != null)
            {
                return Error("Ce nom d'utilisateur existe déjà.");
            }

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return Error("Ce courriel est déjà utilisé.");
            }

            // 4. Créer le compte
            var employee = new User
            {
                UserName = username,
                Email = email,
                PhoneNumber = phoneNumber,
                IsAdmin = selectedRole == AppRoles.Admin
            };

            var result = await _userManager.CreateAsync(
                employee, password);

            if (!result.Succeeded)
                return result;

            // 5. Attribuer le rôle
            var roleResult = await _userManager.AddToRoleAsync(
                employee, selectedRole);

            if (!roleResult.Succeeded)
            {
                // Supprimer le compte si l'attribution échoue
                var deleteResult =
                    await _userManager.DeleteAsync(employee);

                if (!deleteResult.Succeeded)
                {
                    return Error(
                        "Compte créé sans rôle. " +
                        "La suppression a échoué : intervention nécessaire.");
                }

                return roleResult;
            }

            return IdentityResult.Success;
        }

        private static IdentityResult Error(string message)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = message
                });
        }
    }
}
