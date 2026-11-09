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

        public string? CurrentUserName => _session.UserName;

        // pas de rôle (seed actuel) = visible pour pouvoir créer des tickets
        public bool CanCreateTicket => _session.CurrentUser?.Role == null || _session.HasPermission(Permission.CREATE_TICKET);

        public ObservableCollection<Ticket> MyTickets { get; }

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

            CreateTicketCommand = new RelaisCommande(() => _navigation.NavigateTo(Pages.CreateTicket));

            LogoutCommand = new RelaisCommande(() =>
            {
                _session.Logout();
                _navigation.NavigateTo(Pages.Login);
            });

            MyTickets = new ObservableCollection<Ticket>(
                ticketService.GetAllTickets()
                    .Where(t => t.UserId == _session.UserId)
                    .OrderByDescending(t => t.CreatedAt));
        }
    }
}
