using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace MainApp.Services
{
    public class TicketService(AppDbContext context) : ITicketService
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
        /// <param name="districts">Départements des tickets</param>
        /// <returns></returns>
        public IReadOnlyList<Ticket> GetPoolTickets(int level, IEnumerable<string> districts)
        {
            var districtNames = districts.ToList();

            return context.Tickets
                .Where(t => t.Level == level
                         && t.AssignedToId == null
                         && t.TicketStatus != TicketStatus.CLOSED
                         && t.TicketStatus != TicketStatus.RESOLVED
                          //&& (t.District == null || districtNames.Contains(t.District.Name)) // todo on filtre par distric ???
                          )
                .Include(t => t.Client)
                .Include(t => t.TicketUrgency)
                .Include(t => t.District)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .OrderBy(t => t.TicketUrgencyId)
                .ThenBy(t => t.CreatedAt)
                .ToList();
        }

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
            context.Tickets.Add(ticket);
            await context.SaveChangesAsync(); // todo try catch
            return ticket.Id;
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

        public async Task<bool> SaveTicketAsync(Ticket ticket)
        {
            Ticket? existing = await context.Tickets.FindAsync(ticket.Id);
            bool success = false;

            if (existing != null)
            {
                if (!ReferenceEquals(existing, ticket))// copie des valeurs
                    context.Entry(existing).CurrentValues.SetValues(ticket);

                await context.SaveChangesAsync();
                success = true;
            }         
            return true;
        }
    }
}
