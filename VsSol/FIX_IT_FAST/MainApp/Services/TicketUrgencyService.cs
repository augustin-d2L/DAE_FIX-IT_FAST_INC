using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class TicketUrgencyService(AppDbContext context) : ITicketUrgencyService
    {
        public IReadOnlyList<TicketUrgency> GetAllTicketUrgencies() =>
             context.TicketUrgencies.ToList();
    }
}
