
using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class TicketUrgencyService(
        AppDbContext context,
        UserSession session) : ITicketUrgencyService
    {
        // Récupérer toutes les criticités
        public IReadOnlyList<TicketUrgency> GetAllTicketUrgencies()
        {
            return context.TicketUrgencies
                .AsNoTracking()
                .OrderBy(u => u.Priority)
                .ToList();
        }

        // Récupérer une criticité par son identifiant
        public async Task<TicketUrgency?> GetByIdAsync(int id)
        {
            return await context.TicketUrgencies.FindAsync(id);
        }

        // Ajouter une criticité
        public async Task AddAsync(string name, int priority)
        {
            await EnsureAuthorizedAsync();

            await ValidateAsync(name, priority);

            var urgency = new TicketUrgency
            {
                Name = name.Trim(),
                Priority = priority
            };

            context.TicketUrgencies.Add(urgency);

            await context.SaveChangesAsync();
        }

        // Modifier une criticité
        public async Task UpdateAsync(
            int id, string name, int priority)
        {
            await EnsureAuthorizedAsync();

            var urgency = await GetByIdAsync(id);

            if (urgency == null)
            {
                throw new InvalidOperationException(
                    "La criticité est introuvable.");
            }

            await ValidateAsync(name, priority, id);

            urgency.Name = name.Trim();
            urgency.Priority = priority;

            await context.SaveChangesAsync();
        }

        // Supprimer une criticité
        public async Task DeleteAsync(int id)
        {
            await EnsureAuthorizedAsync();

            var urgency = await GetByIdAsync(id);

            if (urgency == null)
            {
                throw new InvalidOperationException(
                    "La criticité est introuvable.");
            }

            bool isUsed = await context.TicketUrgencies
                .AnyAsync(u => u.Id == id && u.Tickets.Any());

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "Impossible de supprimer cette criticité, " +
                    "car elle est utilisée par des tickets.");
            }

            context.TicketUrgencies.Remove(urgency);

            await context.SaveChangesAsync();
        }

        // Vérifier les autorisations
        private async Task EnsureAuthorizedAsync()
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "Vous devez être connecté.");
            }

            var currentUser = await context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == session.UserId);

            if (currentUser == null ||
                currentUser.Role == null ||
                !currentUser.Role.HasPermission(
                    Permission.MANAGE_TICKET_URGENCIES))
            {
                throw new UnauthorizedAccessException(
                    "Vous n'avez pas la permission " +
                    "de gérer les criticités.");
            }
        }

        // Valider les informations
        private async Task ValidateAsync(
            string name, int priority, int? id = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperationException(
                    "Le nom de la criticité est obligatoire.");
            }

            if (priority <= 0)
            {
                throw new InvalidOperationException(
                    "La priorité doit être supérieure à zéro.");
            }

            string normalizedName = name.Trim().ToLower();

            bool nameExists = await context.TicketUrgencies
                .AnyAsync(u =>
                    u.Name.ToLower() == normalizedName &&
                    (!id.HasValue || u.Id != id.Value));

            if (nameExists)
            {
                throw new InvalidOperationException(
                    "Une criticité portant ce nom existe déjà.");
            }
        }
    }
}
