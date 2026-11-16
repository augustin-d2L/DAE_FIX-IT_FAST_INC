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
        private readonly ICommentService _commentService;

        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }
        public IReadOnlyList<District> DistrictList { get; set; }
        public IReadOnlyList<TicketStatus> TicketStatusList { get; } = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>().ToList();
        public IReadOnlyList<Comment> CommentList { get; set; }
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

        private string _commentText;

        public string CommentText
        {
            get => _commentText;
            set
            {
                if (SetProperty(ref _commentText, value))
                {
                    (AddCommentCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }


        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand AddCommentCommand { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session, ITicketUrgencyService ticketUrgencyService, IDisctrictService disctrictService, ICommentService commentService)
            : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;
            _ticketUrgencyService = ticketUrgencyService;
            _districtService = disctrictService;
            _commentService = commentService;

            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            DistrictList = _districtService.GetAllDistricts();

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
            AddCommentCommand = new RelaisCommande(AddComment, CanAddComment);
        }

        #endregion

        #region AddCommment

        private bool CanAddComment() => !String.IsNullOrWhiteSpace(CommentText);
        private async void AddComment()
        {
            await _commentService.AddCommentAsync(new Comment(CommentText, Ticket.Id, _session.CurrentUser.Id));
            CommentText = String.Empty;
            CommentList = _commentService.GetAllCommentsByTicketId(Ticket.Id);
            OnPropertyChanged(nameof(CommentList));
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

            CommentList = _commentService.GetAllCommentsByTicketId(Ticket.Id);

            SelectedUrgency = TicketUrgenciesList.FirstOrDefault(u => u.Id == Ticket.TicketUrgency.Id);
            SelectedDistrict = DistrictList.FirstOrDefault(d => d.Id == Ticket.District.Id);
        }

        #endregion
    }
}