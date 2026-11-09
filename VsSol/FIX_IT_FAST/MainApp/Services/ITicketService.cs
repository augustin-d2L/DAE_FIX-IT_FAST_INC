using MainApp.Models;

namespace MainApp.Services
{
    public interface ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets();

        public Ticket? GetTicketById(int id);

        public Task<bool> CreateTicketAsync(Ticket ticket);
    }
}
