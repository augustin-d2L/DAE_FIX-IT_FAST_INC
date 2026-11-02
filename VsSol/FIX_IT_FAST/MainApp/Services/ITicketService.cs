using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public interface ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets();
    }
}
