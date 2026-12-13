
using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly AppDbContext _context;

        public EmployeeService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ==========================================
        // 1. RÉCUPÉRER LES RÔLES DYNAMIQUEMENT
        // ==========================================

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _roleManager.Roles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        // ==========================================
        // 2. RÉCUPÉRER TOUS LES EMPLOYÉS
        // ==========================================


        public IReadOnlyList<EmployeeListItem> GetAllEmployees()
        {
            return _userManager.Users
                .Include(u => u.Districts)
                .Include(u => u.Role)
                .AsNoTracking()
                .OrderBy(u => u.UserName)
                .ToList()
                .Select(u => new EmployeeListItem(
                    u.Id,
                    u.UserName ?? string.Empty,
                    u.Email ?? string.Empty,
                    u.Role?.Name.ToUpperInvariant() ?? "NONE",
                    u.Districts.Any()
                        ? string.Join(", ",
                            u.Districts.Select(d => d.Name))
                        : "—",
                    u.IsAdmin
                ))
                .ToList();
        }


        // ==========================================
        // 3. RÉINITIALISER LE MOT DE PASSE
        // ==========================================

        public async Task<IdentityResult> ResetPasswordAsync(
            string userId,
            string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return Error("Password is required.");
            }

            if (!Validation.PasswordInputValide(newPassword))
            {
                return Error(
                    $"Password must not contain whitespace and must not exceed {Validation.MaxPasswordLength} characters.");
            }
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return Error("Employé introuvable.");
            }

            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            return await _userManager.ResetPasswordAsync(
                user,
                token,
                newPassword);
        }

        // ==========================================
        // 4. CRÉER UN EMPLOYÉ
        // ==========================================

        public async Task<IdentityResult> CreateEmployeeAsync(
            string username,
            string email,
            string password,
            string selectedRoleId,
            string? phoneNumber = null,
            District? preferredDistrict = null)
        {
            // 1. Vérifier les champs obligatoires

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(selectedRoleId))
            {
                return Error(
                    "Tous les champs obligatoires doivent être remplis.");
            }

            if (!Validation.UsernameValide(username))
            {
                return Error(
                    $"Username contains invalid characters or exceeds {Validation.MaxUsernameLength} characters.");
            }

            if (!Validation.EmailValide(email))
            {
                return Error("Invalid email address.");
            }

            if (!Validation.PasswordInputValide(password))
            {
                return Error(
                    $"Password must not contain whitespace and must not exceed {Validation.MaxPasswordLength} characters.");
            }

            // 2. Récupérer le rôle depuis la base de données

            var role = await _roleManager.FindByIdAsync(
                selectedRoleId);

            if (role == null)
            {
                return Error(
                    "Le rôle sélectionné n'existe pas dans la base de données.");
            }

            if (string.IsNullOrWhiteSpace(role.Name))
            {
                return Error(
                    "Le rôle sélectionné possède un nom invalide.");
            }

            // 3. Vérifier les doublons

            if (await _userManager.FindByNameAsync(username) != null)
            {
                return Error(
                    "Ce nom d'utilisateur existe déjà.");
            }

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return Error(
                    "Ce courriel est déjà utilisé.");
            }

            // 4. Créer le compte avec le RoleId

            var employee = new User
            {
                UserName = username,
                Email = email,
                PhoneNumber = phoneNumber,

                // Relation personnalisée User -> Role
                RoleId = role.Id,

                // Administrateur
                IsAdmin = string.Equals(
                    role.Name,
                    "admin",
                    StringComparison.OrdinalIgnoreCase)
            };

            // 5. Ajouter le district si nécessaire

            if (preferredDistrict != null)
            {
                // Charger le district depuis le DbContext
                // pour éviter d'attacher un objet provenant
                // d'un autre contexte EF Core.

                var district = await _context.District
                    .FindAsync(preferredDistrict.Id);

                if (district == null)
                {
                    return Error(
                        "Le département sélectionné n'existe pas.");
                }

                employee.Districts.Add(district);
            }

            // 6. Enregistrer le compte dans AspNetUsers

            var result = await _userManager.CreateAsync(
                employee,
                password);

            if (!result.Succeeded)
            {
                return result;
            }

            // 7. Attribuer le rôle dans AspNetUserRoles

            var roleResult = await _userManager.AddToRoleAsync(
                employee,
                role.Name);

            if (!roleResult.Succeeded)
            {
                // Supprimer le compte si l'attribution échoue

                var deleteResult =
                    await _userManager.DeleteAsync(employee);

                if (!deleteResult.Succeeded)
                {
                    return Error(
                        "Le compte a été créé sans rôle et " +
                        "sa suppression a échoué. " +
                        "Une intervention est nécessaire.");
                }

                return roleResult;
            }

            return IdentityResult.Success;
        }

        #region Employee/Account Editing

        public async Task<User?> GetEmployeeByIdAsync(string userId)
        {
            return await _userManager.Users
                .Include(u => u.Districts)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        // update everything except pwd (use reset admin instead)
        public async Task<IdentityResult> UpdateEmployeeAsync(string userId, string username, string email,
                                            string selectedRoleId, string? phoneNumber = null, District? preferredDistrict = null)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(selectedRoleId))
                return Error("All fields must be filled before updating the employee.");

            if (!Validation.UsernameValide(username))
            {
                return Error(
                    $"Username contains invalid characters or exceeds {Validation.MaxUsernameLength} characters.");
            }

            if (!Validation.EmailValide(email))
            {
                return Error("Invalid email address.");
            }

            //get first employee, and load districts of user too (force refetch from ef core db)
            User? employee = await _userManager.Users.Include(u => u.Districts).FirstOrDefaultAsync(u => u.Id == userId);

            if (employee == null)
                return Error("Employee not found.");

            if (employee.IsAdmin)
                return Error("Administrator accounts cannot be modified.");

            var role = await _roleManager.FindByIdAsync(selectedRoleId);

            if (role == null || string.IsNullOrWhiteSpace(role.Name))
                return Error("This role does not exist, there must be a mistake.");

            // uniqye, sauf employee
            User? identicalUser = await _userManager.FindByNameAsync(username);

            if (identicalUser != null && identicalUser.Id != employee.Id)
                return Error("This username is already used !\nTo switch two usernames, change one of them to a temporary name, then switch the other one !");

            identicalUser = await _userManager.FindByEmailAsync(email);

            if (identicalUser != null && identicalUser.Id != employee.Id)
                return Error("This email is already used.\nTo switch two values, change one of them to a temporary value, then switch the other one !");

            employee.UserName = username;
            employee.Email = email;
            employee.PhoneNumber = phoneNumber;
            employee.RoleId = role.Id;

            //TODO: Hardening
            employee.IsAdmin = role.Name.Trim().ToLower() == "admin";

            //departement if n2
            if (preferredDistrict != null)
            {
                District newDistrict = await _context.District.FindAsync(preferredDistrict.Id);

                if (newDistrict == null)
                    return Error("This department does not exist.");

                employee.Districts.Clear();
                employee.Districts.Add(newDistrict);
            }

            var result = await _userManager.UpdateAsync(employee);

            if (!result.Succeeded)
                return result;

            // update AspNetUserRoles avec RoleId
            var currentRoles = await _userManager.GetRolesAsync(employee);

            if (!currentRoles.Contains(role.Name))
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(employee, currentRoles);
                if (!removeResult.Succeeded)
                    return removeResult;

                return await _userManager.AddToRoleAsync(employee, role.Name);
            }

            return IdentityResult.Success;
        }

        #endregion

        // ==========================================
        // 5. GESTION DES ERREURS
        // ==========================================

        private static IdentityResult Error(string message)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = message
                });
        }


        public IReadOnlyList<EmployeeListItem> GetTechniansByLevel(int level)
        {
            return _userManager.Users
                .Include(u => u.Districts)
                .Include(u => u.Role)
                .AsNoTracking()
                .Where(u => u.Role.Level.Equals(level)
                    && u.Role.IsTechnician)
                .OrderBy(u => u.UserName)
                .ToList()
                .Select(u => new EmployeeListItem(
                    u.Id,
                    u.UserName ?? string.Empty,
                    u.Email ?? string.Empty,
                    u.Role?.Name.ToUpperInvariant() ?? "NONE",
                    u.Districts.Any()
                        ? string.Join(", ",
                            u.Districts.Select(d => d.Name))
                        : "—",
                    u.IsAdmin
                ))
                .ToList();
        }

    }
}
