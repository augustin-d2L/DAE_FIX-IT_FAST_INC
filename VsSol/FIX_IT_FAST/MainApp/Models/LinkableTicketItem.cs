using System.ComponentModel;

namespace MainApp.Models
{
    // une ligne de l'onglet "Linked tickets" : le ticket + s'il est lié au ticket ouvert
    public class LinkableTicketItem : INotifyPropertyChanged
    {
        public Ticket Ticket { get; }

        private bool _isLinked;
        public bool IsLinked
        {
            get => _isLinked;
            set
            {
                if (_isLinked == value) return;
                _isLinked = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsLinked)));
            }
        }

        public LinkableTicketItem(Ticket ticket, bool isLinked)
        {
            Ticket = ticket;
            _isLinked = isLinked;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
