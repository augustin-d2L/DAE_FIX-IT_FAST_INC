using MainApp.Models;
using MainApp.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public interface ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets();

        public Task<bool> CreateTicketAsync(Ticket ticket);
    }
}