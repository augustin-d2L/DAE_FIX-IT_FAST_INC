using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    // page d'accueil du technicien. TODO: pool N2 + prendre un ticket (sprint 2)
    internal class WorkspaceVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly ITicketService _ticketService;

        public bool CanCreateTicket => _session.HasPermission(Permission.CREATE_TICKET);

        public bool CanTakeTicket => _session.HasPermission(Permission.TAKE_TICKET);

        public ObservableCollection<Ticket> MyTickets { get; }

        public ObservableCollection<Ticket> PoolTickets { get; }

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

        public ICommand CreateTicketCommand { get; }
        public ICommand LogoutCommand { get; }

        #endregion

        #endregion

        public WorkspaceVM(INavigationService navigation, ITicketService ticketService, UserSession session) : base(navigation)
        {
            _session = session;
            _ticketService = ticketService;

            CreateTicketCommand = new RelaisCommande(GoToCreateTicket, () => CanCreateTicket);
            LogoutCommand = new RelaisCommande(Logout);

            if (string.IsNullOrEmpty(_session.UserId))
            {
                _navigation.NavigateTo(Pages.Login);
                return;
            } else if (!_session.HasPermission(Permission.TAKE_TICKET))
            {
                _navigation.NavigateTo(_session.HomePage);
                return;
            }

            MyTickets = new ObservableCollection<Ticket>(ticketService.GetUserTickets(_session.UserId));
            PoolTickets = GetPoolTickets();
        }

        private void GoToCreateTicket() => _navigation.NavigateTo(Pages.CreateTicket);


        private ObservableCollection<Ticket> GetPoolTickets()
        {
            
            if (string.IsNullOrEmpty(_session.UserId))
            {
                Logout();
                _navigation.NavigateTo(Pages.Login);
            }

            if (_session.UserLevel == null)
            {
                return new ObservableCollection<Ticket>(_ticketService.GetAllTickets());
            }
                
            return new ObservableCollection<Ticket>(_ticketService.GetPoolTickets(_session.UserLevel.Value, _session.UserDistricts));
        }

        private void Logout()
        {
            _session.Logout();
            _navigation.NavigateTo(Pages.Login);
        }
    }
}
