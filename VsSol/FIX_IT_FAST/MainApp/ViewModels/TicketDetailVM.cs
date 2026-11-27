using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;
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
        private readonly IEmployeeService _employeeService;

        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; private set; }
        public IReadOnlyList<District> DistrictList { get; private set; }
        public IReadOnlyList<TicketStatus> TicketStatusList { get; } = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>().ToList();
        public IReadOnlyList<Comment> CommentList { get; private set; }
        public IReadOnlyList<CommentType> CommentTypeList { get; private set; }
        public IReadOnlyList<EmployeeListItem> TeamMembers { get; private set; }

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
            set
            {
                if (SetProperty(ref _selectedDistrict, value))
                {
                    (ChangeTicketDistrict as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }
        private EmployeeListItem? _selectedTeamMember;

        public EmployeeListItem? SelectedTeamMember
        {
            get => _selectedTeamMember;
            set
            {
                if (SetProperty(ref _selectedTeamMember, value))
                {
                    (AssignCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }
        public string SendBackToName { get; private set; } = string.Empty;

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

        #region Linked tickets

        private static readonly Dictionary<int, HashSet<int>> _ticketLinks = new();

        public ObservableCollection<LinkableTicketItem> LinkableTickets { get; } = new();

        //filter
        public ICollectionView LinkableTicketsView { get; }

        public int LinkedCount => LinkableTickets.Count(t => t.IsLinked);
        public bool HasNoVisibleLinkableTickets => !LinkableTicketsView.Cast<object>().Any();

        private string _linkSearchText = string.Empty;
        public string LinkSearchText
        {
            get => _linkSearchText;
            set
            {
                if (SetProperty(ref _linkSearchText, value ?? string.Empty))
                    RefreshLinkFilter();
            }
        }

        // show all / filter by linked
        private bool _showOnlyLinked;
        public bool ShowOnlyLinked
        {
            get => _showOnlyLinked;
            set
            {
                if (SetProperty(ref _showOnlyLinked, value))
                {
                    OnPropertyChanged(nameof(ShowAllTickets));
                    RefreshLinkFilter();
                }
            }
        }

        public bool ShowAllTickets
        {
            get => !_showOnlyLinked;
            set => ShowOnlyLinked = !value;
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

        public bool CanAssignTicket => _session.HasPermission(Permission.ASSIGN_TICKET) && SelectedTeamMember != null && Ticket != null && SelectedTeamMember.Id != Ticket.AssignedToId;

        public bool CanTakeTicket => _session.HasPermission(Permission.TAKE_TICKET) && IsAtTicketLevel && Ticket?.AssignedToId == null;

        public bool CanAssign => _session.HasPermission(Permission.ASSIGN_TICKET);
        public bool CanReturnToPool => CanAssign && Ticket?.Level >= 2 && Ticket?.AssignedToId != null;

        // N2/N3 take ticket unassigned de n2/n3 (pool)
        public bool CanTake => _session.HasPermission(Permission.TAKE_TICKET) && IsAtTicketLevel && Ticket?.AssignedToId == null;

        public bool CanResolve => IsMine && Ticket?.TicketStatus != TicketStatus.RESOLVED && Ticket?.TicketStatus != TicketStatus.CLOSED;

        public bool CanEscalate => Ticket?.Level < 3 && (IsMine || _session.HasPermission(Permission.ESCALATE_TICKET));
        public bool CanSendBack => Ticket?.Level > 1 && (IsMine || _session.HasPermission(Permission.ESCALATE_TICKET));
        public bool CanLinkTickets => CanEdit || IsMine;

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand AddCommentCommand { get; }
        public ICommand TakeTicketCommand { get; }
        public ICommand SaveTicketCommand { get; }
        public ICommand ResolveTicketCommand { get; }
        public ICommand EscalateCommand { get; }
        public ICommand SendBackCommand { get; }
        public ICommand AssignCommand { get; }
        public ICommand LinkTicketCommand { get; }
        public ICommand UnlinkTicketCommand { get; }
        public ICommand ChangeTicketDistrict { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session, ITicketUrgencyService ticketUrgencyService, IDisctrictService disctrictService, ICommentService commentService, ICommentTypeService commentTypeService, IEmployeeService employeeService)
            : base(navigation)
        {
            _ticketService = ticketService;
            _session = session;
            _ticketUrgencyService = ticketUrgencyService;
            _districtService = disctrictService;
            _commentService = commentService;
            _commentTypeService = commentTypeService;
            _employeeService = employeeService;

            GoToBackCommand = new AsyncRelayCommand(GoToBack);
            ResolveTicketCommand = new RelaisCommande(ResolveTicket);
            AddCommentCommand = new RelaisCommande(AddComment, CanAddComment);
            SaveTicketCommand = new AsyncRelayCommand(SaveTicket, CanSaveTicket);
            TakeTicketCommand = new RelaisCommande(async () =>
            {
                if (Ticket != null)
                {
                    int id = Ticket.Id;
                    bool ok = await _ticketService.AssignTicket(id, _session.UserId, false);
                    if (!ok)
                    {
                        MessageBox.Show("Ce ticket a déjà été pris par quelqu'un d'autre.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    ReloadTicket(id);
                }
            }, () => CanTakeTicket);
            SendBackCommand = new RelaisCommande(async () =>
            {
                if (Ticket != null)
                {
                    EscalateTicket(Ticket.Id, false);
                }
            }, () => CanSendBack);

            EscalateCommand = new RelaisCommande(async () =>
           {
               if (Ticket != null)
               {
                   EscalateTicket(Ticket.Id, true);
               }
           }, () => CanEscalate);

            AssignCommand = new RelaisCommande(AssignTicket, () => CanAssignTicket);

            // linked tickets (CommandParameter =LinkableTicketItem)
            LinkableTicketsView = CollectionViewSource.GetDefaultView(LinkableTickets);
            LinkableTicketsView.Filter = FilterLinkableTicket;
            LinkTicketCommand = new RelaisCommandeParametre(p => LinkTicket(p as LinkableTicketItem), p => p is LinkableTicketItem && CanLinkTickets);
            UnlinkTicketCommand = new RelaisCommandeParametre(p => UnlinkTicket(p as LinkableTicketItem), p => p is LinkableTicketItem && CanLinkTickets);
            ChangeTicketDistrict = new RelaisCommande(async () =>
            {

                if (Ticket != null && SelectedDistrict != null)
                {
                    await SaveTicketDistrict();
                    if (_session.UserDistrictIds.Contains(SelectedDistrict.Id))
                    {
                        await ReloadTicket(Ticket.Id);
                    }
                    else
                    {
                        MessageBox.Show("Le district du ticket a été modifié.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        _navigation.NavigateTo(_session.HomePage);
                    }
                }
            }, () => CanEscalate && SelectedDistrict.Id != Ticket.DistrictId);
        }

        #endregion

        #region Escalate / SendBack

        private async void EscalateTicket(int id, bool escalate)
        {
            bool ok = await _ticketService.EscalateTicket(id, escalate);
            if (!ok)
            {
                MessageBox.Show("Ce ticket ne peut pas être escaladé.", "Info", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _navigation.NavigateTo(_session.HomePage);
        }
        #endregion

        #region Linked tickets

        // permissions from workspace
        private IEnumerable<Ticket> GetAccessibleTickets()
        {
            if (_session.UserLevel == null)
                return _ticketService.GetAllTickets();

            int level = _session.UserLevel.Value;

            if (_session.HasPermission(Permission.ASSIGN_TICKET))
                return _ticketService.GetLevelTickets(level);

            // tech = ticket + ses pool
            var tickets = new List<Ticket>();
            if (_session.UserId != null)
                tickets.AddRange(_ticketService.GetUserTickets(_session.UserId));
            if (_session.HasPermission(Permission.TAKE_TICKET))
                tickets.AddRange(_ticketService.GetPoolTickets(level, _session.UserDistricts));

            return tickets;
        }

        private void LoadLinkableTickets()
        {
            if (Ticket == null)
                return;

            var linkedIds = GetLinks(Ticket.Id);

            var tickets = GetAccessibleTickets()
                .Where(t => t.Id != Ticket.Id)
                .ToList();

            foreach (int id in linkedIds.Where(id => !tickets.Any(t => t.Id == id)))
            {
                var extra = _ticketService.GetTicketById(id);
                if (extra != null)
                    tickets.Add(extra);
            }

            LinkableTickets.Clear();
            // show linked first order
            foreach (var t in tickets.DistinctBy(t => t.Id)
                                     .OrderByDescending(t => linkedIds.Contains(t.Id))
                                     .ThenByDescending(t => t.CreatedAt))
            {
                LinkableTickets.Add(new LinkableTicketItem(t, linkedIds.Contains(t.Id)));
            }

            RefreshLinkFilter();
        }

        private bool FilterLinkableTicket(object obj)
        {
            if (obj is not LinkableTicketItem item)
                return false;

            if (ShowOnlyLinked && !item.IsLinked)
                return false;

            string s = LinkSearchText.Trim().TrimStart('#');
            if (s.Length == 0)
                return true;

            var t = item.Ticket;
            return t.Id.ToString().Contains(s)
                || (t.Title?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
                || (t.Client?.Name?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        private void RefreshLinkFilter()
        {
            LinkableTicketsView.Refresh();
            OnPropertyChanged(nameof(LinkedCount));
            OnPropertyChanged(nameof(HasNoVisibleLinkableTickets));
        }

        private static HashSet<int> GetLinks(int ticketId)
        {
            if (!_ticketLinks.TryGetValue(ticketId, out var ids))
            {
                ids = new HashSet<int>();
                _ticketLinks[ticketId] = ids;
            }
            return ids;
        }

        private void LinkTicket(LinkableTicketItem? item)
        {
            if (Ticket == null || item == null || item.Ticket.Id == Ticket.Id)
                return;

            GetLinks(Ticket.Id).Add(item.Ticket.Id);
            GetLinks(item.Ticket.Id).Add(Ticket.Id); // lien dans les 2 sens

            item.IsLinked = true;
            RefreshLinkFilter();
        }

        private void UnlinkTicket(LinkableTicketItem? item)
        {
            if (Ticket == null || item == null)
                return;

            GetLinks(Ticket.Id).Remove(item.Ticket.Id);
            GetLinks(item.Ticket.Id).Remove(Ticket.Id);

            item.IsLinked = false;
            RefreshLinkFilter(); //reshow ordered list if unlinked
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

        #region SaveTicket

        private bool CanSaveTicket() => Ticket != null;
        private async Task SaveTicket()
        {

            Ticket.TicketUrgency = SelectedUrgency;
            Ticket.TicketUrgencyId = SelectedUrgency.Id;
            Ticket.TicketReferee.LevelTwoUserId = null;

            await _ticketService.SaveTicketAsync(Ticket);
            await ReloadTicket(Ticket.Id);
        }

        private async Task SaveTicketDistrict()
        {
            Ticket.District = SelectedDistrict;
            Ticket.DistrictId = SelectedDistrict.Id;
            if(Ticket.Level !=1)
            {
                Ticket.AssignedToId = null;
            }
            

            await _ticketService.SaveTicketAsync(Ticket);
        }

        #endregion

        #region Resolve Ticket

        private async void ResolveTicket()
        {
            bool hasUseful = Ticket.Comments.Any(c => c.IsUseful == true);
            if (hasUseful)
            {
                Ticket.TicketStatus = TicketStatus.RESOLVED;
                await SaveTicket();
                await GoToBack();
            }
            else
                MessageBox.Show("sauvegarde impossible du ticket, il faut un minimum d'une infromation pertinente à la résolution pour pouvoir résoudre le ticket", "Info", MessageBoxButton.OK);
        }

        #endregion

        #region Navigation

        protected override void OnNavigatedTo(int ticketId)
        {
            ShowOnlyLinked = false;
            LinkSearchText = string.Empty;
            ReloadTicket(ticketId);
        }


        private void RefreshVisibility()
        {
            foreach (var name in new[] { nameof(CanEdit), nameof(CanChangeUrgency), nameof(CanChangeStatus), nameof(CanSave),
                                         nameof(CanAssign), nameof(CanTakeTicket), nameof(CanReturnToPool), nameof(CanTake), nameof(CanResolve),
                                         nameof(CanEscalate), nameof(CanSendBack), nameof(CanLinkTickets), nameof(SelectedTeamMember) })
                OnPropertyChanged(name);
        }

        private async Task ReloadTicket(int ticketId)
        {
            Ticket = _ticketService.GetTicketById(ticketId);
          

            if (Ticket == null)
            {
                MessageBox.Show($"Ticket #{ticketId} not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                _navigation.NavigateTo(_session.HomePage);
                return;
            }
            Ticket = Ticket.DeepCopy(Ticket);
            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            DistrictList = _districtService.GetAllDistricts();


            if (Ticket.TicketStatus == TicketStatus.RESOLVED || Ticket.TicketStatus == TicketStatus.CLOSED)
            {
                CommentTypeList = _commentTypeService.GetNoteType();
            }
            else
                CommentTypeList = _commentTypeService.GetAllCommentTypes();

            CommentList = _commentService.GetAllCommentsByTicketId(Ticket.Id);
            Ticket.Comments = CommentList as List<Comment>;
            OnPropertyChanged(nameof(CommentList));
            OnPropertyChanged(nameof(DistrictList));
            OnPropertyChanged(nameof(TicketUrgenciesList));
            OnPropertyChanged(nameof(CommentTypeList));
            OnPropertyChanged(nameof(TeamMembers));
            OnPropertyChanged(nameof(SendBackToName));

            SelectedUrgency = TicketUrgenciesList.FirstOrDefault(u => u.Id == Ticket.TicketUrgency.Id);
            SelectedDistrict = DistrictList.FirstOrDefault(d => d.Id == Ticket.District.Id);
            TeamMembers = _employeeService.GetTechniansByLevel(Ticket.Level);
            SelectedTeamMember = TeamMembers.FirstOrDefault(m => m.Id == Ticket.AssignedToId);
            SendBackToName = LastUserName();
            LoadLinkableTickets();
            RefreshVisibility();
            (TakeTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
        }

        private async void AssignTicket()
        {
            if (Ticket == null || SelectedTeamMember == null)
                return;

            int id = Ticket.Id;
            bool ok = await _ticketService.AssignTicket(id, SelectedTeamMember.Id, true);

            if (!ok)
            {
                MessageBox.Show("Impossible d'assigner ce ticket.", "Info", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show($"Ticket #{id} assigné avec succès à {SelectedTeamMember.UserName}.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            ReloadTicket(id);
        }
        private string LastUserName()
        {
            var referee = Ticket?.TicketReferee;
            if (referee == null)
            {
                return string.Empty;
            }


            User? target = Ticket!.Level switch
            {
                2 => referee.LevelOneUser,
                3 => referee.LevelTwoUser,
                _ => null
            };

            return target?.UserName ?? string.Empty; ;
        }

        private async Task GoToBack()
        {
            Ticket.Dispose();
            _navigation.NavigateTo(_session.HomePage);
        }
        #endregion
    }
}