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
        private readonly ILinkedTicketService _linkedTicketService;
        private readonly ITicketImageService _ticketImageService;
        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; private set; }
        public IReadOnlyList<District> DistrictList { get; private set; }
        public IReadOnlyList<TicketStatus> TicketStatusList { get; } = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>().Where(t => t != TicketStatus.RESOLVED).ToList();
        public IReadOnlyList<Comment> CommentList { get; private set; }
        public IReadOnlyList<CommentType> CommentTypeList { get; private set; }
        public IReadOnlyList<EmployeeListItem> TeamMembers { get; private set; }
        public IReadOnlyList<TicketHistoryDisplay> TicketHistoryList { get; private set; }
        = new List<TicketHistoryDisplay>();
        private bool _isAddingComment;
        #endregion

        #region Properties
        public ICommand CreateKnowledgeArticleCommand { get; }

        public bool CanCreateKnowledgeArticle =>
            Ticket != null &&
            (Ticket.TicketStatus == TicketStatus.RESOLVED ||
             Ticket.TicketStatus == TicketStatus.CLOSED) &&
            _session.HasPermission(Permission.VIEW_KNOWLEDGE_BASE) &&
            (_session.HasPermission(Permission.CREATE_KNOWLEDGE_ARTICLE) ||
             _session.HasPermission(Permission.MANAGE_KNOWLEDGE_BASE)) &&
            (_session.IsAdmin ||
             _session.HasPermission(Permission.MANAGE_TICKETS) ||
             Ticket.AssignedToId == _session.UserId ||
             Ticket.CreatedById == _session.UserId);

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
                    RaiseCommandsCanExecuteChanged();
                }
            }
        }
        private void RaiseCommandsCanExecuteChanged()
        {
            foreach (var cmd in new[] { TakeTicketCommand, EscalateCommand, SendBackCommand, AssignCommand, ChangeTicketDistrict, ResolveTicketCommand })
            {
                (cmd as RelaisCommande)?.RaiseCanExecuteChanged();
            }
               

            foreach (var cmd in new[] { SaveTicketCommand, LinkTicketCommand, UnlinkTicketCommand })
            {
                (cmd as AsyncRelayCommand)?.RaiseCanExecuteChanged();
            }
            OnPropertyChanged(nameof(CanCreateKnowledgeArticle));

            (CreateKnowledgeArticleCommand as RelaisCommande)?
                .RaiseCanExecuteChanged();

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
        #region Ticket Images

        public ObservableCollection<TicketImage> TicketImages { get; } = new();

        public int ImageCount => TicketImages.Count;

        public int MaxImages => TicketImageService.MaxImagesPerTicket;

        public bool HasImages => TicketImages.Count > 0;

        private TicketImage? _selectedImage;

        public TicketImage? SelectedImage
        {
            get => _selectedImage;
            set => SetProperty(ref _selectedImage, value);
        }

        private bool _isLoadingImages;

        public bool IsLoadingImages
        {
            get => _isLoadingImages;
            private set => SetProperty(ref _isLoadingImages, value);
        }

        private string _imageError = string.Empty;

        public string ImageError
        {
            get => _imageError;
            private set => SetProperty(ref _imageError, value);
        }
        private async Task LoadTicketImagesAsync(int ticketId)
        {
            IsLoadingImages = true;
            ImageError = string.Empty;

            SelectedImage = null;
            TicketImages.Clear();

            try
            {
                var images = await _ticketImageService
                    .GetByTicketIdAsync(ticketId);

                if (Ticket?.Id != ticketId)
                    return;

                foreach (var image in images)
                {
                    TicketImages.Add(image);
                }

                SelectedImage = TicketImages.FirstOrDefault();
            }
            catch (UnauthorizedAccessException)
            {
                ImageError = "You do not have permission to view these images.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);

                ImageError = "Unable to load ticket images.";
            }
            finally
            {
                IsLoadingImages = false;

                OnPropertyChanged(nameof(ImageCount));
                OnPropertyChanged(nameof(HasImages));
            }
        }

        #endregion

        #region Linked tickets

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
        private bool IsTicketInputValid()
        {
            return Ticket != null
                && Validation.EstObligatoire(Ticket.Title)
                && Validation.LongueurValide(
                    Ticket.Title, 1, Validation.MaxTicketTitleLength)
                && Validation.EstObligatoire(Ticket.Description)
                && Validation.LongueurValide(
                    Ticket.Description, 1,
                    Validation.MaxTicketDescriptionLength)
                && SelectedDistrict != null
                && SelectedUrgency != null;
        }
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
        public ICommand OpenLinkedTicketCommand { get; }
        public ICommand ChangeTicketDistrict { get; }

        #endregion

        #region Constructor

        public TicketDetailVM(INavigationService navigation, ITicketService ticketService, UserSession session, ITicketUrgencyService ticketUrgencyService, IDisctrictService disctrictService, ICommentService commentService, ICommentTypeService commentTypeService, 
            IEmployeeService employeeService, ILinkedTicketService linkedTicketService,
            ITranslateService translateService, ITicketImageService ticketImageService)
            : base(navigation, translateService)
        {
            _ticketService = ticketService;
            _session = session;
            _ticketUrgencyService = ticketUrgencyService;
            _districtService = disctrictService;
            _commentService = commentService;
            _commentTypeService = commentTypeService;
            _employeeService = employeeService;
            _linkedTicketService = linkedTicketService;
            _ticketImageService = ticketImageService;
            CreateKnowledgeArticleCommand = new RelaisCommande(
                    () =>
                    {
                        if (CanCreateKnowledgeArticle && Ticket != null)
                        {
                            _navigation.NavigateTo(
                                Pages.KnowledgeBase,
                                Ticket.Id);
                        }
                    },
                    () => CanCreateKnowledgeArticle);
            GoToBackCommand = new AsyncRelayCommand(GoToBack);
            ResolveTicketCommand = new RelaisCommande(ResolveTicket);
            AddCommentCommand = new RelaisCommande(AddComment, CanAddComment);
            SaveTicketCommand = new AsyncRelayCommand(SaveTicket, CanSaveTicket);
            TakeTicketCommand = new RelaisCommande(async () =>
            {
                await RunSafeAsync(async () =>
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
                }, "Erreur lors de la prise du ticket");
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
            LinkTicketCommand = new AsyncRelayCommand(p => LinkTicketAsync(p as LinkableTicketItem),
                                          p => p is LinkableTicketItem && CanLinkTickets);
            UnlinkTicketCommand = new AsyncRelayCommand(p => UnlinkTicketAsync(p as LinkableTicketItem),
                                                        p => p is LinkableTicketItem && CanLinkTickets);
            ChangeTicketDistrict = new RelaisCommande(async () =>
            {
                await RunSafeAsync(async () =>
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
                            MessageBox.Show("Le département du ticket a été modifié.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            _navigation.NavigateTo(_session.HomePage);
                        }
                    }
                }, "Erreur lors de la modification du district du ticket");
            }, () => CanEscalate && SelectedDistrict != null && SelectedDistrict.Id != Ticket?.DistrictId);
            OpenLinkedTicketCommand = new RelaisCommandeParametre(p =>
            {
                if (p is LinkableTicketItem item)
                    _navigation.NavigateTo(Pages.TicketDetail, item.Ticket.Id);
            });
        }

        #endregion

        #region Escalate / SendBack

        private async void EscalateTicket(int id, bool escalate)
        {
            await RunSafeAsync(async () =>
            {
                bool ok = await _ticketService.EscalateTicket(id, escalate);
                if (!ok)
                {
                    MessageBox.Show("Ce ticket ne peut pas être escaladé.", "Info", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _navigation.NavigateTo(_session.HomePage);
            }, "Erreur lors de l'escalade du ticket");
        }
        #endregion

        #region Linked tickets

        // permissions from workspace
        private void LoadLinkableTickets()
        {
            if (Ticket == null)
                return;

            var linkedTickets = _linkedTicketService.GetLinkedTickets(Ticket.Id);
            var linkedIds = linkedTickets.Select(t => t.Id).ToHashSet();

            var tickets = _ticketService.GetAllTickets()
                .Where(t => t.Id != Ticket.Id)
                .Concat(linkedTickets) // les tickets liés s'affichent même hors de mon niveau/pool
                .DistinctBy(t => t.Id)
                .OrderByDescending(t => linkedIds.Contains(t.Id))
                .ThenByDescending(t => t.CreatedAt);

            LinkableTickets.Clear();
            foreach (var t in tickets)
                LinkableTickets.Add(new LinkableTicketItem(t, linkedIds.Contains(t.Id)));

            RefreshLinkFilter();
            RefreshVisibility();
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

        private async Task LinkTicketAsync(LinkableTicketItem? item)
        {
            await RunSafeAsync(async () =>
            {
                if (Ticket == null || item == null || item.Ticket.Id == Ticket.Id)
                    return;

                if (!await _linkedTicketService.LinkTicketAsync(Ticket.Id, item.Ticket.Id))
                {
                    MessageBox.Show("Impossible de lier ce ticket.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                item.IsLinked = true;
                RefreshLinkFilter();
            }, "Impossible de lier le ticket.");
        }

        private async Task UnlinkTicketAsync(LinkableTicketItem? item)
        {
            await RunSafeAsync(async () =>
            {
                if (Ticket == null || item == null)
                    return;

                if (!await _linkedTicketService.UnlinkTicketAsync(Ticket.Id, item.Ticket.Id))
                {
                    MessageBox.Show("Impossible de délier ce ticket.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                item.IsLinked = false;
                RefreshLinkFilter();
            }, "Impossible de délier le ticket.");
        }

        #endregion

        #region AddCommment

        private bool CanAddComment()
        {
            return !_isAddingComment
                && Ticket != null
                && _session.CurrentUser != null
                && Validation.EstObligatoire(CommentText)
                && Validation.LongueurValide(
                    CommentText, 1, Validation.MaxCommentLength)
                && SelectedCommentType != null;
        }

        private async void AddComment()
        {
            if (!CanAddComment())
                return;

            _isAddingComment = true;

            (AddCommentCommand as RelaisCommande)?
                .RaiseCanExecuteChanged();

            try
            {
                await RunSafeAsync(async () =>
                {
                    int ticketId = Ticket!.Id;

                    var comment = new Comment(
                        CommentText.Trim(),
                        ticketId,
                        _session.CurrentUser.Id,
                        SelectedCommentType.Id);

                    await _commentService.AddCommentAsync(comment);

                    if (Ticket?.Id != ticketId)
                        return;

                    CommentText = string.Empty;

                    CommentList = _commentService
                        .GetAllCommentsByTicketId(ticketId);

                    OnPropertyChanged(nameof(CommentList));

                }, "Unable to add the comment.");
            }
            finally
            {
                _isAddingComment = false;

                (AddCommentCommand as RelaisCommande)?
                    .RaiseCanExecuteChanged();
            }
        }


        #endregion

        #region SaveTicket

        // district/urgence sont set à la fin du load, avant ça save crash
        private bool CanSaveTicket() => Ticket != null && SelectedDistrict != null && SelectedUrgency != null;
        private async Task SaveTicket()
        {
            if (!CanSaveTicket())
                return;

            if (!IsTicketInputValid())
            {
                MessageBox.Show(
                    "Please check the ticket title, description, district and urgency.",
                    "Validation error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Ticket.Title = Ticket.Title.Trim();
            Ticket.Description = Ticket.Description.Trim();

            Ticket.District = SelectedDistrict;
            Ticket.DistrictId = SelectedDistrict.Id;

            Ticket.TicketUrgency = SelectedUrgency;
            Ticket.TicketUrgencyId = SelectedUrgency.Id;

            await _ticketService.SaveTicketAsync(Ticket);
            await ReloadTicket(Ticket.Id);
        }


        private async Task SaveTicketDistrict()
        {
            Ticket.District = SelectedDistrict;
            Ticket.DistrictId = SelectedDistrict.Id;
            if (Ticket.Level != 1)
            {
                Ticket.AssignedToId = null;
            }


            await _ticketService.SaveTicketAsync(Ticket);
        }

        #endregion

        #region Resolve Ticket

        private async void ResolveTicket()
        {
            await RunSafeAsync(async () =>
            {
                await ReloadTicket(Ticket.Id);
                if (!CanResolve || !IsTicketInputValid())
                    return;
                bool hasUseful = Ticket?.Comments?.Any(c => c.IsUseful == true) ?? false;
                if (hasUseful)
                {
                    Ticket.TicketStatus = TicketStatus.RESOLVED;
                    Ticket.ResolvedAt = DateTime.Now;
                    await SaveTicket();
                    await GoToBack();
                }
                else
                    MessageBox.Show("Impossible de sauvegarder le ticket : vous devez renseigner au moins une information pertinente pour sa résolution.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }, "Impossible de résoudre le ticket.");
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
            await RunSafeAsync(async () =>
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
                CommentTypeList = _commentTypeService.GetAllCommentTypes();
                CommentList = _commentService.GetAllCommentsByTicketId(Ticket.Id);

                if (Ticket.TicketStatus == TicketStatus.RESOLVED || Ticket.TicketStatus == TicketStatus.CLOSED)
                {
                    CommentTypeList = _commentTypeService.GetNoteType();
                }
                else
                    CommentTypeList = _commentTypeService.GetAllCommentTypes();

                Ticket.Comments = CommentList as List<Comment>;

                TicketHistoryList = await _ticketService.GetTicketHistoryDisplayAsync(Ticket.Id);
                OnPropertyChanged(nameof(TicketHistoryList));
                await LoadTicketImagesAsync(ticketId);

                SelectedUrgency = TicketUrgenciesList.FirstOrDefault(u => u.Id == Ticket.TicketUrgency.Id);
                SelectedDistrict = DistrictList.FirstOrDefault(d => d.Id == Ticket.District.Id);
                TeamMembers = _employeeService.GetTechniansByLevel(Ticket.Level);
                SelectedTeamMember = TeamMembers.FirstOrDefault(m => m.Id == Ticket.AssignedToId);
                SendBackToName = LastUserName();

                LoadLinkableTickets();
                RefreshVisibility();
                (TakeTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();

                OnPropertyChanged(nameof(CommentList));
                OnPropertyChanged(nameof(TicketHistoryList));
                OnPropertyChanged(nameof(DistrictList));
                OnPropertyChanged(nameof(TicketUrgenciesList));
                OnPropertyChanged(nameof(CommentTypeList));
                OnPropertyChanged(nameof(TeamMembers));
                OnPropertyChanged(nameof(SendBackToName));
            }, "Impossible de charger les détails du ticket.");
        }

        private async void AssignTicket()
        {
            await RunSafeAsync(async () =>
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
            }, "Impossible d'assigner le ticket.");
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