using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Shapes;

namespace MainApp.Services
{
    class LinkedTicketService(AppDbContext context) : ILinkedTicketService
    {
        public IReadOnlyList<Ticket> GetLinkedTickets(int ticketId)
        {
            var linkedIds = context.TicketRelateds
                .Where(r => r.TicketId == ticketId || r.TicketLinkId == ticketId)
                .Select(r => r.TicketId == ticketId ? r.TicketLinkId : r.TicketId)
                .ToList();

            return context.Tickets
                .Where(t => linkedIds.Contains(t.Id))
                .Include(t => t.Client)
                .Include(t => t.TicketUrgency)
                .ToList();
        }

        public async Task<bool> LinkTicketAsync(int ticketId, int linkedTicketId)
        {
            if (ticketId == linkedTicketId)
                return false;

            var existingLink = await context.TicketRelateds
                .FirstOrDefaultAsync(r => (r.TicketId == ticketId && r.TicketLinkId == linkedTicketId) ||
                                          (r.TicketId == linkedTicketId && r.TicketLinkId == ticketId));
            if (existingLink != null)
                return false;

            var newLink = new TicketRelated
            {
                TicketId = ticketId,
                TicketLinkId = linkedTicketId
            };
            context.TicketRelateds.Add(newLink);

            try
            {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                context.Entry(newLink).State = EntityState.Detached;
                return false;
            }
        }

        public async Task<bool> UnlinkTicketAsync(int ticketId, int linkedTicketId)
        {
            var existingLink = await context.TicketRelateds
                .FirstOrDefaultAsync(r => (r.TicketId == ticketId && r.TicketLinkId == linkedTicketId) ||
                                          (r.TicketId == linkedTicketId && r.TicketLinkId == ticketId));
            if (existingLink == null)
                return false;
            context.TicketRelateds.Remove(existingLink);
            try
            {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                context.Entry(existingLink).State = EntityState.Unchanged;
                return false;
            }
        }
    }
}
