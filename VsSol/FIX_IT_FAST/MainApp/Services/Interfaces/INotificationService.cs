using MainApp.Models;

namespace MainApp.Services.Interfaces
{
    public interface INotificationService
    {
        public Task<List<Notification>> GetForUserAsync(string userId);

        public Task DeleteAllAsync(string userId);

        public List<Notification> SentBack(Ticket ticket);

        public List<Notification> NewInPool(Ticket ticket);
    }
}
