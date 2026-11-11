using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class DashboardVM : BaseVM
    {
        private const int StatusResolvedId = 3;
        private const int StatusClosedId = 4;

        //TODO: Make dynamic Urgency = 6hrs, etc - ask client what late equals to in time
        private static readonly TimeSpan LateAfter = TimeSpan.FromDays(2);

        #region Fields

        private readonly UserSession _session;
        private readonly ITicketService _ticketService;

        private readonly IReadOnlyList<Ticket> _allTickets;

        public ObservableCollection<Ticket> FilteredTickets { get; }

        public string? CurrentUserName => _session.UserName;

        public int CountTotal => _allTickets.Count;
        public int CountUnassigned => _allTickets.Count(t => IsOpen(t) && t.UserId == null);
        public int CountInProgress => _allTickets.Count(t => IsOpen(t) && t.UserId != null);
        public int CountLate => _allTickets.Count(t => IsOpen(t) && DateTime.Now - t.CreatedAt > LateAfter);

        private Ticket? _selectedTicket;
        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                if (SetProperty(ref _selectedTicket, value) && value != null)
                    _navigation.NavigateTo(Pages.TicketDetail, value.Id);
            }
        }

        #region Commands

        public ICommand LogoutCommand { get; }
        public ICommand OpenTicketCommand { get; }

        #endregion

        #endregion

        public DashboardVM(INavigationService navigation, ITicketService ticketService, UserSession session) : base(navigation)
        {
            _session = session;
            _ticketService = ticketService;

            LogoutCommand = new RelaisCommande(() =>
            {
                _session.Logout();
                _navigation.NavigateTo(Pages.Login);
            });
            OpenTicketCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is Ticket ticket)
                {
                    _navigation.NavigateTo(Pages.TicketDetail, ticket.Id);
                }
            });

            _allTickets = _ticketService.GetAllTickets();
            FilteredTickets = new ObservableCollection<Ticket>(_allTickets);
        }

        private static bool IsOpen(Ticket t) => t.TicketStatus != TicketStatus.RESOLVED && t.TicketStatus != TicketStatus.CLOSED;
    }
}
