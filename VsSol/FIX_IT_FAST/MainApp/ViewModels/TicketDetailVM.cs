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
        private readonly ICommentTypeService _commentTypeService;

        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }
        public IReadOnlyList<District> DistrictList { get; set; }
        public IReadOnlyList<TicketStatus> TicketStatusList { get; } = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>().ToList();
        public IReadOnlyList<Comment> CommentList { get; set; }
        public IReadOnlyList<CommentType> CommentTypeList { get; }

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

        private CommentType _selectedCommentType;

        public CommentType SelectedCommentType
        {
            get => _selectedCommentType; 
            set
            {
                if (SetProperty(ref _selectedCommentType, value))
                {
                    (AddCommentCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }


        #endregion

        #region Visibility (according to role)

        // ticket assigned to current user 
        private bool IsMine => Ticket != null && Ticket.AssignedToId == _session.UserId;

        // show only current N level tickets
        private bool IsAtTicketLevel => Ticket != null && _session.UserLevel == Ticket.Level;

        // lead + admin: edit, urgency, assign, back to pool
        public bool CanEdit => _session.HasPermission(Permission.EDIT_TICKET);
        public bool CanChangeUrgency => CanEdit;
        public bool CanChangeStatus => CanEdit || IsMine;
        public bool CanSave => CanEdit || CanChangeStatus;

        public bool CanAssign => _session.HasPermission(Permission.ASSIGN_TICKET);
        public bool CanReturnToPool => CanAssign && Ticket?.Level >= 2 && Ticket?.AssignedToId != null;

        // N2/N3 take ticket unassigned de n2/n3 (pool)
        public bool CanTake => _session.HasPermission(Permission.TAKE_TICKET) && IsAtTicketLevel && Ticket?.AssignedToId == null;

        public bool CanResolve => IsMine && Ticket?.TicketStatus != TicketStatus.RESOLVED && Ticket?.TicketStatus != TicketStatus.CLOSED;

        public bool CanEscalate => Ticket?.Level < 3 && (IsMine || _session.HasPermission(Permission.ESCALATE_TICKET));
        public bool CanSendBack => Ticket?.Level > 1 && (IsMine || _session.HasPermission(Permission.ESCALATE_TICKET));

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand AddCommentCommand { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session, ITicketUrgencyService ticketUrgencyService, IDisctrictService disctrictService, ICommentService commentService, ICommentTypeService commentTypeService)
            : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;
            _ticketUrgencyService = ticketUrgencyService;
            _districtService = disctrictService;
            _commentService = commentService;
            _commentTypeService = commentTypeService;

            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            DistrictList = _districtService.GetAllDistricts();
            CommentTypeList = _commentTypeService.GetAllCommentTypes();

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
            AddCommentCommand = new RelaisCommande(AddComment, CanAddComment);
        }

        #endregion

        #region AddCommment

        private bool CanAddComment() => !String.IsNullOrWhiteSpace(CommentText) && SelectedCommentType != null;
        private async void AddComment()
        {
            await _commentService.AddCommentAsync(new Comment(CommentText, Ticket.Id, _session.CurrentUser.Id, SelectedCommentType.Id));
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
                return;
            }

            CommentList = _commentService.GetAllCommentsByTicketId(Ticket.Id);

            SelectedUrgency = TicketUrgenciesList.FirstOrDefault(u => u.Id == Ticket.TicketUrgency.Id);
            SelectedDistrict = DistrictList.FirstOrDefault(d => d.Id == Ticket.District.Id);

            RefreshVisibility();
        }

            
        private void RefreshVisibility()
        {
            foreach (var name in new[] { nameof(CanEdit), nameof(CanChangeUrgency), nameof(CanChangeStatus), nameof(CanSave),
                                         nameof(CanAssign), nameof(CanReturnToPool), nameof(CanTake), nameof(CanResolve),
                                         nameof(CanEscalate), nameof(CanSendBack) })
                OnPropertyChanged(name);
        }

        #endregion
    }
}