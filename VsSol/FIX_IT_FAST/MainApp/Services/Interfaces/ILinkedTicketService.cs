using MainApp.Models;

namespace MainApp.Services.Interfaces
{
    // liens entre tickets (problème global -> plusieurs tickets liés ensemble)
    // pour l'instant c'est FakeLinkedTicketService qui l'implémente, le vrai service viendra avec le backend
    public interface ILinkedTicketService
    {
        public IReadOnlyList<Ticket> GetLinkedTickets(int ticketId);

        public Task<bool> LinkTicketAsync(int ticketId, int linkedTicketId);

        public Task<bool> UnlinkTicketAsync(int ticketId, int linkedTicketId);
    }
}
