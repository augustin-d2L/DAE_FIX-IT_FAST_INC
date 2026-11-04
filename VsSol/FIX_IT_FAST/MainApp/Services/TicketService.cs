using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public class TicketService(AppDbContext context) : ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets() =>
             context.Tickets
                 .Include(t => t.Client)
                 .Include(t => t.TicketStatus)
                 .Include(t => t.TicketUrgency)
                 .Include(t => t.District)
                 .Include(t => t.User)
                 .ToList();

        public void CreateTicket(Ticket ticket)
        {
            context.Tickets.Add(ticket);
            context.SaveChanges();
        }
    }
}