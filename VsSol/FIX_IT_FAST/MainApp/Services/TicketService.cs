using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace MainApp.Services
{
    public class TicketService(
    AppDbContext context,
    UserSession session,
    INotificationService notificationService) : ITicketService
    {
        // lu direct dans la db, sinon le context (vit toute l'app) redonne les vieilles valeurs
        private IQueryable<Ticket> FreshTickets => context.Tickets.AsNoTracking();

        public IReadOnlyList<Ticket> GetAllTickets() =>
             context.Tickets.Where(t => t.TicketStatus != Models.Enums.TicketStatus.CLOSED) // todo ticket resolved ???
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.CreatedBy)
                 .Include(t => t.AssignedTo)
                 .OrderBy(t => t.AssignedTo == null ? 0 : 1)
                 .ThenBy(t => t.TicketUrgency)
                 .ThenBy(t => t.CreatedAt)
                 .ToList();

        public IReadOnlyList<Ticket> GetLevelTickets(int level) =>
             FreshTickets.Where(t => t.Level == level && t.TicketStatus != Models.Enums.TicketStatus.CLOSED) // todo ticket resolved ???
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.CreatedBy)
                 .Include(t => t.AssignedTo)
                 .OrderBy(t => t.AssignedTo == null ? 0 : 1)
                 .ThenBy(t => t.TicketUrgency)
                 .ThenBy(t => t.CreatedAt)
                 .ToList();

        /// <summary>
        /// Filtre les tickets ouverts selon le niveau et le district
        /// </summary>
        /// <param name="level">Niveau de l'équipe</param>
        /// <param name="userDistrictIds">Identifiants des départements des tickets</param>
        /// <returns></returns>
        public IReadOnlyList<Ticket> GetPoolTickets(int level, IEnumerable<int> userDistrictIds)
        {
            var ids = userDistrictIds.ToList();

            return FreshTickets
                    .Where(t => t.Level == level
             && t.AssignedToId == null
             && t.TicketStatus != TicketStatus.CLOSED
             && t.TicketStatus != TicketStatus.RESOLVED
             && (level != 2 || t.DistrictId == null || ids.Contains(t.DistrictId)))
                .Include(t => t.Client)
                .Include(t => t.TicketUrgency)
                .Include(t => t.District)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .OrderBy(t => t.TicketUrgencyId)
                .ThenBy(t => t.CreatedAt)
                .ToList();
        }
        private static readonly HashSet<string> TrackedFields = new()
        {
            nameof(Ticket.Title),
            nameof(Ticket.Description),
            nameof(Ticket.Level),
            nameof(Ticket.ClientId),
            nameof(Ticket.TicketStatus),
            nameof(Ticket.TicketUrgencyId),
            nameof(Ticket.DistrictId),
            nameof(Ticket.AssignedToId)
        };
        public Ticket? GetTicketById(int id) =>
             context.Tickets
                 .Include(t => t.Client)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.AssignedTo)
                 .Include(t => t.CreatedBy)
                 .Include(t => t.TicketReferee).ThenInclude(r => r.LevelOneUser)
                 .Include(t => t.TicketReferee).ThenInclude(r => r.LevelTwoUser)
                 .Include(t => t.TicketReferee).ThenInclude(r => r.LevelThreeUser)
                 .FirstOrDefault(t => t.Id == id);

        public IReadOnlyList<Ticket> GetUserTickets(string userId) =>
                FreshTickets
                    .Where(t => t.AssignedToId == userId && t.TicketStatus != Models.Enums.TicketStatus.CLOSED)
                    .Include(t => t.Client)
                    .Include(t => t.TicketUrgency)
                    .Include(t => t.District)
                    .Include(t => t.AssignedTo)
                    .Include(t => t.CreatedBy)
                    .OrderBy(t => t.TicketUrgency)
                    .ThenBy(t => t.CreatedAt)
                    .ToList();

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "You must be logged in.");
            }

            if (!session.HasPermission(Permission.CREATE_TICKET))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to create tickets.");
            }

            if (ticket.Images.Count > TicketImageService.MaxImagesPerTicket)
            {
                throw new InvalidOperationException(
                    $"A ticket cannot contain more than " +
                    $"{TicketImageService.MaxImagesPerTicket} images.");
            }

            foreach (var image in ticket.Images)
            {
                TicketImageService.ValidateImageData(
                    image.ImageData,
                    image.ContentType);

                image.FileName = Path.GetFileName(image.FileName);

                if (string.IsNullOrWhiteSpace(image.FileName) ||
                    image.FileName.Length > 255)
                {
                    throw new InvalidOperationException(
                        "Invalid image file name.");
                }

                image.Id = 0;
                image.TicketId = 0;
                image.Ticket = ticket;

                image.UploadedById = session.UserId;
                image.UploadedBy = session.CurrentUser!;
                image.UploadedAt = DateTime.UtcNow;
            }

            context.Tickets.Add(ticket);

            try
            {
                await context.SaveChangesAsync();

                return ticket.Id;
            }
            catch
            {
                foreach (var image in ticket.Images.ToList())
                {
                    context.Entry(image).State = EntityState.Detached;
                }

                if (ticket.TicketReferee != null)
                {
                    context.Entry(ticket.TicketReferee).State =
                        EntityState.Detached;
                }

                context.Entry(ticket).State = EntityState.Detached;

                throw;
            }
        }
        public async Task<List<TicketHistoryDisplay>> GetTicketHistoryDisplayAsync(
    int ticketId)
        {
            var histories = await GetTicketHistoryAsync(ticketId);

            var users = await context.Set<User>()
    .AsNoTracking()
    .ToDictionaryAsync(
        u => u.Id,
        u => u.UserName ?? "Unknown user");

            var clients = (await context.Set<Client>()
                .AsNoTracking()
                .ToListAsync())
                .ToDictionary(c => c.Id.ToString(), c => c.Name);

            var districts = (await context.Set<District>()
                .AsNoTracking()
                .ToListAsync())
                .ToDictionary(d => d.Id.ToString(), d => d.Name);

            var urgencies = (await context.Set<TicketUrgency>()
                .AsNoTracking()
                .ToListAsync())
                .ToDictionary(u => u.Id.ToString(), u => u.Name);

            var groups = histories.GroupBy(h => new
            {
                h.ActionId,
                LegacyId = h.ActionId == null ? h.Id : 0
            });

            var result = new List<TicketHistoryDisplay>();

            foreach (var group in groups)
            {
                var first = group.First();

                var details = group.Select(h =>
                {
                    var oldValue = ResolveHistoryValue(
                        h.FieldName, h.OldValue,
                        users, clients, districts, urgencies);

                    var newValue = ResolveHistoryValue(
                        h.FieldName, h.NewValue,
                        users, clients, districts, urgencies);

                    var fieldLabel = h.FieldName switch
                    {
                        nameof(Ticket.AssignedToId) => "Assigned to",
                        nameof(Ticket.ClientId) => "Client",
                        nameof(Ticket.DistrictId) => "Department",
                        nameof(Ticket.TicketUrgencyId) => "Urgency",
                        nameof(Ticket.TicketStatus) => "Status",
                        _ => h.FieldName
                    };

                    return $"{fieldLabel}: {oldValue} → {newValue}";
                });

                result.Add(new TicketHistoryDisplay
                {
                    ChangedAt = first.ChangedAt,
                    ModifiedBy = first.User?.UserName ?? "Unknown user",
                    Action = GetHistoryAction(group),
                    Details = string.Join(Environment.NewLine, details)
                });
            }

            return result
                .OrderByDescending(h => h.ChangedAt)
                .ToList();
        }
        private static string GetHistoryAction(
    IEnumerable<TicketHistory> histories)
        {
            var changes = histories.ToList();

            var levelChange = changes.FirstOrDefault(
                h => h.FieldName == nameof(Ticket.Level));

            if (levelChange != null &&
                int.TryParse(levelChange.OldValue, out int oldLevel) &&
                int.TryParse(levelChange.NewValue, out int newLevel))
            {
                if (newLevel > oldLevel)
                    return "Escalated";

                if (newLevel < oldLevel)
                    return "Sent back";
            }

            var assignmentChange = changes.FirstOrDefault(
                h => h.FieldName == nameof(Ticket.AssignedToId));

            if (assignmentChange != null)
            {
                return string.IsNullOrWhiteSpace(assignmentChange.NewValue)
                    ? "Unassigned"
                    : "Assigned";
            }

            var statusChange = changes.FirstOrDefault(
                h => h.FieldName == nameof(Ticket.TicketStatus));

            if (statusChange != null)
            {
                return statusChange.NewValue switch
                {
                    "RESOLVED" => "Resolved",
                    "CLOSED" => "Closed",
                    _ => "Status changed"
                };
            }

            return "Edited";
        }
        private static string ResolveHistoryValue(
    string fieldName,
    string? value,
    Dictionary<string, string> users,
    Dictionary<string, string> clients,
    Dictionary<string, string> districts,
    Dictionary<string, string> urgencies)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fieldName == nameof(Ticket.AssignedToId)
                    ? "Unassigned"
                    : "—";
            }

            return fieldName switch
            {
                nameof(Ticket.AssignedToId) =>
                    users.GetValueOrDefault(value, "Unknown user"),

                nameof(Ticket.ClientId) =>
                    clients.GetValueOrDefault(value, "Unknown client"),

                nameof(Ticket.DistrictId) =>
                    districts.GetValueOrDefault(value, "Unknown department"),

                nameof(Ticket.TicketUrgencyId) =>
                    urgencies.GetValueOrDefault(value, "Unknown urgency"),

                _ => value
            };
        }
        public async Task<bool> AssignTicket(int id, string userId, bool forceAssign = false)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var ticket = await context.Tickets.Include(t => t.TicketReferee).FirstOrDefaultAsync(t => t.Id == id);
                if (ticket == null)
                {
                    return false;
                }
                if (!forceAssign && ticket.AssignedToId != null)
                {
                    return false;
                }

                ticket.TicketReferee ??= new TicketReferee { TicketId = ticket.Id };

                ticket.AssignedToId = userId;
                ticket.UpdatedAt = DateTime.UtcNow;
                ticket.TicketStatus = TicketStatus.IN_PROGRESS;

                switch (ticket.Level)
                {
                    case 1:
                        ticket.TicketReferee.LevelOneUserId = userId;
                        break;
                    case 2:
                        ticket.TicketReferee.LevelTwoUserId = userId;
                        break;
                    default:
                        ticket.TicketReferee.LevelThreeUserId = userId;
                        break;
                }
                try
                {
                    TrackTicketChanges(ticket.Id);
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    Console.WriteLine($"Error tracking ticket changes: {ex.Message}");
                }


                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }

        }


        private void TrackTicketChanges(int ticketId)
        {
            context.ChangeTracker.DetectChanges();

            var entry = context.ChangeTracker
                .Entries<Ticket>()
                .FirstOrDefault(e =>
                    e.Entity.Id == ticketId &&
                    e.State == EntityState.Modified);

            if (entry == null)
                return;

            var userId = session.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException(
                    "No authenticated user.");
            }

            var changedAt = DateTime.UtcNow;
            var actionId = Guid.NewGuid();

            foreach (var property in entry.Properties)
            {
                if (!property.IsModified)
                    continue;

                if (!TrackedFields.Contains(property.Metadata.Name))
                    continue;

                if (Equals(property.OriginalValue, property.CurrentValue))
                    continue;

                var history = new TicketHistory
                {
                    ActionId = actionId,
                    TicketId = entry.Entity.Id,
                    UserId = userId,
                    ChangedAt = changedAt,
                    FieldName = property.Metadata.Name,
                    OldValue = property.OriginalValue?.ToString(),
                    NewValue = property.CurrentValue?.ToString()
                };

                context.TicketHistories.Add(history);
            }
        }

        public async Task<bool> EscalateTicket(int id, bool isUpper)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            var config = await context.Config.FirstOrDefaultAsync();

            config.MaxTicketLevel = config.MaxTicketLevel;

            try
            {
                var ticket = await context.Tickets.Include(t => t.TicketReferee).FirstOrDefaultAsync(t => t.Id == id);
                if (ticket == null)
                {
                    return false;
                }
                if (ticket.TicketReferee == null)
                {
                    ticket.TicketReferee = new TicketReferee { TicketId = ticket.Id };
                }


                if (isUpper)
                {
                    if (ticket.Level >= config.MaxTicketLevel)
                    {
                        return false;
                    }
                    ticket.AssignedToId = null;
                    ticket.Level++;
                }
                else
                {
                    if (ticket.Level <= 1)
                    {
                        return false;
                    }
                    ticket.Level--;
                    ticket.AssignedToId = ticket.Level switch
                    {
                        1 => ticket.TicketReferee?.LevelOneUserId,
                        2 => ticket.TicketReferee?.LevelTwoUserId,
                        _ => ticket.TicketReferee?.LevelThreeUserId
                    };
                }

                ticket.UpdatedAt = DateTime.UtcNow;

                TrackTicketChanges(ticket.Id);

                // up = notiff new in pool, down = sent notif back to last user
                context.Notifications.AddRange(isUpper ? notificationService.NewInPool(ticket) : notificationService.SentBack(ticket));

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<List<TicketHistory>> GetTicketHistoryAsync(int ticketId)
        {
            return await context.TicketHistories
                .AsNoTracking()
                .Include(h => h.User)
                .Where(h => h.TicketId == ticketId)
                .OrderByDescending(h => h.ChangedAt)
                .ThenByDescending(h => h.Id)
                .ToListAsync();
        }
        public async Task<bool> SaveTicketAsync(Ticket ticket)
        {
            Ticket? existing = await context.Tickets.FindAsync(ticket.Id);

            if (existing == null)
                return false;

            if (!ReferenceEquals(existing, ticket))
            {
                context.Entry(existing).CurrentValues.SetValues(ticket);
            }

            TrackTicketChanges(existing.Id);

            await context.SaveChangesAsync();

            return true;
        }
    }
}
