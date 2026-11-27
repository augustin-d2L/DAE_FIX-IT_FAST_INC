using MainApp.Models;

namespace MainApp.Services.Interfaces
{
    // liens entre tickets (problème global -> plusieurs tickets liés ensemble)
    // pour l'instant c'est FakeLinkedTicketService qui l'implémente, le vrai service viendra avec le backend
    public interface ILinkedTicketService
    {
        public IReadOnlyList<Ticket> GetLinkedTickets(int ticketId);

        // tickets qu'on peut lier : pas le ticket lui-même, pas ceux déjà liés
        public IReadOnlyList<Ticket> SearchLinkableTickets(int ticketId, string search);

        public Task<bool> LinkTicketAsync(int ticketId, int linkedTicketId);

        public Task<bool> UnlinkTicketAsync(int ticketId, int linkedTicketId);
    }
}
