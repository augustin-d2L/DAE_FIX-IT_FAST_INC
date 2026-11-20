using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public class TicketUrgencyService(AppDbContext context) : ITicketUrgencyService
    {
        public IReadOnlyList<TicketUrgency> GetAllTicketUrgencies() =>
             context.TicketUrgencies.OrderBy(u => u.Priority).ToList();
    }
}
