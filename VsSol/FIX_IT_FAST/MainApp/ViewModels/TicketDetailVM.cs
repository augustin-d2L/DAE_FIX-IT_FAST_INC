using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TicketDetailVM : NavigableVM<int>
    {
        #region Fields

        private readonly ITicketService _ticketService;
        private readonly UserSession _session;

        #endregion

        #region Properties

        private Ticket? _ticket;
        public Ticket? Ticket
        {
            get => _ticket;
            private set => SetProperty(ref _ticket, value);
        }

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session)
            : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
        }

        #endregion

        #region Navigation

        protected override void OnNavigatedTo(int ticketId)
        {
            Ticket = _ticketService.GetTicketById(ticketId);

            if (Ticket == null)
            {
                MessageBox.Show($"Ticket #{ticketId} not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                _navigation.NavigateTo(_session.HomePage);
            }
        }

        #endregion
    }
}