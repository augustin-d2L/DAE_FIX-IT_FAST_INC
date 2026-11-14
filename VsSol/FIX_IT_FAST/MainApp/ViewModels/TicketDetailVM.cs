using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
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

        private readonly UserSession _session;
        private readonly ITicketService _ticketService;
        private readonly ITicketUrgencyService _ticketUrgencyService;
        private readonly IDisctrictService _districtService;

        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }
        public IReadOnlyList<District> DistrictList { get; set; }
        public IReadOnlyList<TicketStatus> TicketStatusList { get; } = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>().ToList();
        #endregion

        #region Properties

        private Ticket? _ticket;
        public Ticket? Ticket
        {
            get => _ticket;
            private set => SetProperty(ref _ticket, value);
        }

        private TicketUrgency _selectedUrgency;

        public TicketUrgency SelectedUrgency
        {
            get => _selectedUrgency; 
            set => SetProperty(ref _selectedUrgency, value);
        }

        private District _selectedDistrict;

        public District SelectedDistrict
        {
            get => _selectedDistrict;
            set => SetProperty(ref _selectedDistrict, value);
        }

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session, ITicketUrgencyService ticketUrgencyService, IDisctrictService disctrictService)
            : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;
            _ticketUrgencyService = ticketUrgencyService;
            _districtService = disctrictService;

            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            DistrictList = _districtService.GetAllDistricts();
            //foreach (var status in TicketStatus)
            //{

            //}
            //TicketStatusList = TicketStatusExtensions.String()//Enum.GetNames(typeof(TicketStatus)).ToList();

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

            //SelectedUrgency = Ticket.TicketUrgency;
            SelectedUrgency = TicketUrgenciesList.FirstOrDefault(u => u.Id == Ticket.TicketUrgency.Id);
            SelectedDistrict = DistrictList.FirstOrDefault(d => d.Id == Ticket.District.Id);
        }

        #endregion
    }
}