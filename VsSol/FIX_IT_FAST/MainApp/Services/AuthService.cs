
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

            if (!Validation.UsernameValide(identifier) &&
                !Validation.EmailValide(identifier))
            {
                return null;
            }


            var users = _userManager.Users
                .Include(u => u.Role)
                .Include(u => u.Districts);

            var normalizedUsername =
                _userManager.NormalizeName(identifier);

            User? user = await users.FirstOrDefaultAsync(
                u => u.NormalizedUserName == normalizedUsername);

            if (user == null && Validation.EmailValide(identifier))
            {
                var normalizedEmail =
                    _userManager.NormalizeEmail(identifier);

                user = await users.FirstOrDefaultAsync(
                    u => u.NormalizedEmail == normalizedEmail);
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

            // pour ping admin compte inactif notification
            user.LastLoginAt = DateTime.Now;
            await _userManager.UpdateAsync(user);

            return user;
        }
    }
}
