using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace MainApp.Services
{
    public class TicketService(
    AppDbContext context,
    UserSession session) : ITicketService
    {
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
             context.Tickets.Where(t => t.Level == level && t.TicketStatus != Models.Enums.TicketStatus.CLOSED) // todo ticket resolved ???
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

            return context.Tickets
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
                context.Tickets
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
