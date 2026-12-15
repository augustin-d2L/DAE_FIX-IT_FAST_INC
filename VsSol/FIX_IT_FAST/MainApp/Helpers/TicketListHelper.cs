using MainApp.Models;
using System.Collections.ObjectModel;

namespace MainApp.Helpers
{
    public static class TicketListHelper
    {
        // remplace la liste juste si de quoi a changé, sinon le scroll pis la sélection sautent à chaque refresh
        public static void SyncWith(this ObservableCollection<Ticket> list, IEnumerable<Ticket> fresh)
        {
            var freshList = fresh.ToList();
            if (list.Select(Key).SequenceEqual(freshList.Select(Key)))
                return;

            list.Clear();
            foreach (var ticket in freshList)
                list.Add(ticket);
        }

        private static string Key(Ticket t) =>
            $"{t.Id}|{t.TicketStatus}|{t.AssignedToId}|{t.TicketUrgencyId}|{t.Title}|{t.UpdatedAt}";
    }
}
