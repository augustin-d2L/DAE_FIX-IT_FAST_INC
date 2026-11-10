using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.AspNetCore.Http;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Interop;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TeamDashboardVM : BaseVM
    {
        #region Fields
        private readonly ITicketService _ticketService;
        private readonly UserSession _session;

        private Ticket? _ticket;
        public Ticket? Ticket
        {
            get => _ticket;
            private set => SetProperty(ref _ticket, value);
        }

        public bool CanAssignTicket => _session.HasPermission(Permission.ASSIGN_TICKET);

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        private IReadOnlyList<Ticket> _allTickets;

        public ObservableCollection<Ticket> FilteredTickets { get; set; }


        private int _countTotal;
        public int CountTotal
        {
            get => _countTotal;
            private set => SetProperty(ref _countTotal, value);
        }

        private int _countUnassigned;
        public int CountUnassigned
        {
            get => _countUnassigned;
            private set => SetProperty(ref _countUnassigned, value);
        }

        private int _countInProgress;
        public int CountInProgress
        {
            get => _countInProgress;
            private set => SetProperty(ref _countInProgress, value);
        }

        private int _countLate;
        public int CountLate
        {
            get => _countLate;
            private set => SetProperty(ref _countLate, value);
        }


        public ICommand FilterCommand { get; }
        public ICommand LogoutCommand { get; }

        #endregion

        public TeamDashboardVM(INavigationService navigation, ITicketService ticketService, UserSession session) : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
            LogoutCommand = new RelaisCommande(Logout);

            if (!CanAssignTicket)
            {
                MessageBox.Show("You don't have permission to access this page.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                _navigation.NavigateTo(_session.HomePage);
            }
        }


        private async Task LoadData()
        {
            // adapt to your service: tickets visible at the lead's level
            var level = _session.UserLevel ?? 0 ;
            _allTickets = _ticketService.GetAllTicketsByLevel(level);
            FilteredTickets = new ObservableCollection<Ticket>(_allTickets);

            CountTotal = _allTickets.Count;
            CountUnassigned = _allTickets.Count(t => t.UserId == null);
            CountInProgress = _allTickets.Count(t => t.TicketStatus.Name.Equals("en attente", StringComparison.CurrentCultureIgnoreCase));
            CountLate = 0; // todo correspond à quoi ?

        }

        private void Logout()
        {
            _session.Logout();
            _navigation.NavigateTo(Pages.Login);
        }
    }
}
