using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.ObjectModel;
using System.Windows;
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

        public ObservableCollection<Ticket> MyTickets { get; } = new();
        public ObservableCollection<Ticket> PoolTickets { get; } = new();

        private Ticket? _selectedTicket;
        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                if (SetProperty(ref _selectedTicket, value) && value != null)
                {
                    _navigation.NavigateTo(Pages.TicketDetail, value.Id);
                }
            }
        }

        #region Commands

        public ICommand CreateTicketCommand { get; }
        public ICommand LogoutCommand { get; }

        public ICommand TakeTicketCommand { get; }

        public ICommand OpenTicketCommand { get; }

        #endregion

        #endregion

        public WorkspaceVM(INavigationService navigation, ITicketService ticketService, UserSession session) : base(navigation)
        {
            _session = session;
            _ticketService = ticketService;

            CreateTicketCommand = new RelaisCommande(GoToCreateTicket, () => CanCreateTicket);
            LogoutCommand = new RelaisCommande(Logout);
            TakeTicketCommand = new RelaisCommande(t => TakeTicket(t as Ticket), t => t is Ticket && CanTakeTicket);
            OpenTicketCommand = new RelaisCommande((p) => {
                if (p is Ticket t)
                {
                    _navigation.NavigateTo(Pages.TicketDetail, t.Id);
                }
            },
            (t) => t is Ticket);

            if (string.IsNullOrEmpty(_session.UserId))
            {
                _navigation.NavigateTo(Pages.Login);
                return;
            }
            else if (!_session.HasPermission(Permission.TAKE_TICKET))
            {
                _navigation.NavigateTo(_session.HomePage);
                return;
            }
            
            
            MyTickets = new ObservableCollection<Ticket>(ticketService.GetUserTickets(_session.UserId));
            if(CanTakeTicket)
            {
                PoolTickets = GetPoolTickets();
            }
            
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

        private async void TakeTicket(Ticket ticket)
        {
            if (!CanTakeTicket || _session.UserId == null)
            {
                MessageBox.Show($"You don't have permission to take some ticket.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var canAssign = await _ticketService.AssignTicket(ticket.Id, _session.UserId);

            if (!canAssign)
            {
                MessageBox.Show($"The ticket is already assigned.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            PoolTickets.Remove(ticket);
            MyTickets.Add(ticket);

            _navigation.NavigateTo(Pages.TicketDetail, ticket.Id);
        }
    }
}
