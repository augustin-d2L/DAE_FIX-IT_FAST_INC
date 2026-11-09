
using MainApp.Constants;
using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class EmployeeService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public EmployeeService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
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
