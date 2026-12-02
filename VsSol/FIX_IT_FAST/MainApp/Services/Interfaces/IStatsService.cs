using MainApp.Models;

namespace MainApp.Services.Interfaces
{
    public interface IStatsService
    {
        public IReadOnlyList<Ticket> GetTickets();

        public IReadOnlyList<User> GetTechnicians();

        public User? GetUser(string userId);

        public IReadOnlyDictionary<string, string> GetUserNames();

        public IReadOnlyList<TicketHistory> GetLevelChanges();

        public IReadOnlyList<TicketHistory> GetUserHistory(string userId, int max);

        public IReadOnlyList<Comment> GetUserComments(string userId, int max);
    }
}
