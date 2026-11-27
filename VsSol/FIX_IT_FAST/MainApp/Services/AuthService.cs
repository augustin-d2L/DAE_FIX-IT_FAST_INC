
using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class AuthService
    {
        private readonly UserManager<User> _userManager;

        public AuthService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<User?> LoginAsync(
            string identifier,
            string password)
        {
            if (string.IsNullOrWhiteSpace(identifier) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            identifier = identifier.Trim();

            User? user;

            if (identifier.Contains('@'))
            {
                user = await _userManager.Users.Include(u => u.Role)
                    .Include(u => u.Districts)
                    .FirstOrDefaultAsync(u => u.NormalizedEmail == _userManager.NormalizeEmail(identifier));
            }
            else
            {
                user = await _userManager.Users.Include(u => u.Role)
                    .Include(u => u.Districts)
                    .FirstOrDefaultAsync(u => u.NormalizedUserName == _userManager.NormalizeName(identifier));
            }

            if (user == null)
                return null;

            // Vérifier si le compte est verrouillé
            if (await _userManager.IsLockedOutAsync(user))
                return null;

            // Vérifier le mot de passe et gérer
            // les tentatives échouées si activées
            bool valid = await _userManager
                .CheckPasswordAsync(user, password);

            if (!valid)
            {
                if (_userManager.SupportsUserLockout)
                {
                    await _userManager
                        .AccessFailedAsync(user);
                }

                return null;
            }

            if (_userManager.SupportsUserLockout)
            {
                await _userManager
                    .ResetAccessFailedCountAsync(user);
            }

            return user;
        }
    }
}
