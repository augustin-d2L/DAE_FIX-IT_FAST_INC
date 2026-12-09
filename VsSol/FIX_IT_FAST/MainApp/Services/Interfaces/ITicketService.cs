using MainApp.Models;

namespace MainApp.Services
{
    public interface ITicketService
    {
        public IReadOnlyList<Ticket> GetAllTickets();

        public IReadOnlyList<Ticket> GetUserTickets(string userId);

        public IReadOnlyList<Ticket> GetLevelTickets(int level);

        public IReadOnlyList<Ticket> GetPoolTickets(int level, IEnumerable<int> userDistricts);

        public Ticket? GetTicketById(int id);

        public Task<int> CreateTicketAsync(Ticket ticket);

        public Task<bool> AssignTicket(int id, string userId, bool forceAssign);

        public Task<bool> EscalateTicket(int id, bool isUpper);

        public Task<bool> SaveTicketAsync(Ticket ticket);
        Task<List<TicketHistory>> GetTicketHistoryAsync(int ticketId);
        Task<List<TicketHistoryDisplay>> GetTicketHistoryDisplayAsync(int ticketId);
    }
}
