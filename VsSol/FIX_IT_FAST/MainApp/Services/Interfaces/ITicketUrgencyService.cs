
using MainApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public interface ITicketUrgencyService
    {
        IReadOnlyList<TicketUrgency> GetAllTicketUrgencies();

        Task<TicketUrgency?> GetByIdAsync(int id);

        Task AddAsync(string name, int priority);

        Task UpdateAsync(int id, string name, int priority);

        Task DeleteAsync(int id);
    }
}
