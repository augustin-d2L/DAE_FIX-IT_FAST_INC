
using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class RoleService
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly UserSession _session;

        public RoleService(
            RoleManager<Role> roleManager,
            UserManager<User> userManager,
            UserSession session)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _session = session;
        }

        // Récupérer les rôles existants
        public async Task<List<Role>> GetRolesAsync()
        {
            return await _roleManager.Roles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        // Modifier les permissions d'un rôle
        public async Task<IdentityResult> UpdateRolePermissionsAsync(
            string roleId,
            Permission permissions)
        {
            // 1. Vérifier la session
            if (!_session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(_session.UserId))
            {
                return Failure("Vous devez être connecté.");
            }

            // 2. Vérifier les droits actuels dans la base de données
            var currentUser = await _userManager.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == _session.UserId);

            if (currentUser == null ||
                currentUser.Role == null ||
                !currentUser.Role.HasPermission(Permission.MANAGE_ROLES))
            {
                return Failure(
                    "Vous n'avez pas la permission de gérer les rôles.");
            }

            // 3. Vérifier les paramètres
            if (string.IsNullOrWhiteSpace(roleId))
            {
                return Failure("L'identifiant du rôle est obligatoire.");
            }

            const Permission allowedPermissions =
                Permission.CREATE_TICKET |
                Permission.EDIT_TICKET |
                Permission.ADD_COMMENT |
                Permission.TAKE_TICKET |
                Permission.ASSIGN_TICKET |
                Permission.ESCALATE_TICKET |
                Permission.ARCHIVE_TICKET |
                Permission.CREATE_CLIENT |
                Permission.EDIT_CLIENT |
                Permission.MANAGE_EMPLOYEES |
                Permission.MANAGE_COMPANY |
                Permission.MANAGE_ROLES |
                Permission.MANAGE_DISTRICTS |
                Permission.MANAGE_TICKETS |
                Permission.MANAGE_TICKET_URGENCIES |
                Permission.VIEW_STATS |
                Permission.VIEW_WALLBOARD |
                Permission.VIEW_KNOWLEDGE_BASE |
                Permission.CREATE_KNOWLEDGE_ARTICLE |
                Permission.MANAGE_KNOWLEDGE_BASE;

            if ((permissions & ~allowedPermissions) != Permission.NONE)
            {
                return Failure(
                    "Certaines permissions sont invalides.");
            }

            // 4. Rechercher le rôle à modifier
            var role = await _roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                return Failure("Le rôle est introuvable.");
            }

            // 5. Empêcher la suppression du dernier accès
            // permettant de gérer les rôles
            bool removesManageRoles =
                role.HasPermission(Permission.MANAGE_ROLES) &&
                !PermissionExtensions.HasPermission(
                    permissions,
                    Permission.MANAGE_ROLES);

            if (removesManageRoles)
            {
                bool anotherManagerExists =
                    await _userManager.Users
                        .AsNoTracking()
                        .Include(u => u.Role)
                        .AnyAsync(u =>
                            u.Role != null &&
                            u.Role.Id != roleId &&
                            (((long)u.Role.Permissions &
                              (long)Permission.MANAGE_ROLES) != 0));

                if (!anotherManagerExists)
                {
                    return Failure(
                        "Impossible de retirer MANAGE_ROLES : " +
                        "aucun autre utilisateur ne possède " +
                        "cette permission.");
                }
            }

            if (permissions == allowedPermissions)
            {
                permissions = Permission.ALL;
            }

            role.Permissions = permissions;

            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                _session.RefreshRolePermissions(roleId, permissions);
            }

            return result;
        }

        private static IdentityResult Failure(string message)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = message
                });
        }
    }
}
