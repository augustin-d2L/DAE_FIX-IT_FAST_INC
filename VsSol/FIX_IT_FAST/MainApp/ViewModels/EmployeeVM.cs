using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class EmployeeVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly EmployeeService _employeeService;

        private readonly IReadOnlyList<EmployeeListItem> _allUsers;

        // employé ciblé par le dialog de reset
        private EmployeeListItem? _resetTarget;

        public ObservableCollection<EmployeeListItem> Users { get; }

        public string? CurrentUserName => _session.UserName;

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilter();
            }
        }

        private int _unreadMessagesCount;

        public string? UnreadMessagesBadge => _unreadMessagesCount <= 0 ? null : (_unreadMessagesCount > 9 ? "9+" : _unreadMessagesCount.ToString());


        public bool CanManageTicketUrgencies => _session.HasPermission(Permission.MANAGE_TICKET_URGENCIES);

        #region Reset password dialog

        private bool _isResetDialogOpen;
        public bool IsResetDialogOpen
        {
            get => _isResetDialogOpen;
            set => SetProperty(ref _isResetDialogOpen, value);
        }

        public string ResetTargetName => _resetTarget?.UserName ?? string.Empty;

        private string _resetPassword = string.Empty;
        public string ResetPassword
        {
            get => _resetPassword;
            set => SetProperty(ref _resetPassword, value ?? string.Empty);
        }

        private string _resetPasswordConfirm = string.Empty;
        public string ResetPasswordConfirm
        {
            get => _resetPasswordConfirm;
            set => SetProperty(ref _resetPasswordConfirm, value ?? string.Empty);
        }

        private string _resetError = string.Empty;
        public string ResetError
        {
            get => _resetError;
            set
            {
                if (SetProperty(ref _resetError, value))
                    OnPropertyChanged(nameof(HasResetError));
            }
        }

        public bool HasResetError => !string.IsNullOrEmpty(ResetError);

        private bool _isResetting;

        #endregion

        #region Commands

        public ICommand LogoutCommand { get; }
        public ICommand NewUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand GoToClientsCommand { get; }
        public ICommand GoToReferenceListsCommand { get; }

        public ICommand ResetPasswordCommand { get; }
        public ICommand CancelResetCommand { get; }
        public ICommand ConfirmResetCommand { get; }
        public ICommand GoToRolePermissionsCommand { get; }
        public ICommand GoToTicketUrgenciesCommand { get; }
        public ICommand GoToStatsCommand { get; }
        public ICommand EmployeeStatsCommand { get; }

        public ICommand GoToMessageCommand { get; }

        #endregion

        #endregion

        public EmployeeVM(INavigationService navigation, EmployeeService employeeService, UserSession session, ITranslateService translateService, IMessageSupportService messageSupportService) : base(navigation, translateService)
        {
            _session = session;
            _employeeService = employeeService;

            _unreadMessagesCount =  messageSupportService.CountUnread();

            LogoutCommand = new RelaisCommande(() =>
            {
                _session.Logout();
                _navigation.NavigateTo(Pages.Login);
            });

            // était dans le DashboardVM (team lead) avant, c'est une affaire d'admin
            NewUserCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.CreateOrEditAccount);
            });

            GoToMessageCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.TicketSupportList);
            });

            EditUserCommand = new RelaisCommandeParametre(
    parameter =>
    {
        if (parameter is EmployeeListItem user
            && !user.IsAdmin
            && _session.HasPermission(Permission.MANAGE_EMPLOYEES))
        {
            _navigation.NavigateTo(
                Pages.CreateOrEditAccount, user);
        }
    },
    parameter =>
        parameter is EmployeeListItem user
        && !user.IsAdmin
        && _session.HasPermission(Permission.MANAGE_EMPLOYEES)
);
            GoToTicketUrgenciesCommand = new RelaisCommande(
                    () =>
                    {
                        if (CanManageTicketUrgencies)
                        {
                            _navigation.NavigateTo(Pages.TicketUrgencies);
                        }
                    },
                    () => CanManageTicketUrgencies
                );

            GoToClientsCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.ClientsAndCompanies),
                () => _session.HasPermission(Permission.MANAGE_COMPANY) || _session.HasPermission(Permission.CREATE_CLIENT));

            //TODO: ReferenceListsVM not registered in nav -> NavigateTo throws. Enable when done


            GoToReferenceListsCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.ReferenceLists),
                () => false);

            ResetPasswordCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is EmployeeListItem user)
                    OpenResetDialog(user);
            });
            GoToStatsCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.Stats),
                () => _session.HasPermission(Permission.VIEW_STATS));

            EmployeeStatsCommand = new RelaisCommandeParametre(
                parametre =>
                {
                    if (parametre is EmployeeListItem user)
                        _navigation.NavigateTo(Pages.EmployeeStats, (user.Id, Pages.Employees));
                },
                _ => _session.HasPermission(Permission.VIEW_STATS));

            GoToRolePermissionsCommand = new RelaisCommande(
                () =>
                {
                    if (_session.HasPermission(Permission.MANAGE_ROLES))
                    {
                        _navigation.NavigateTo(Pages.RolePermissions);
                    }
                },
                () => _session.HasPermission(Permission.MANAGE_ROLES)
            );
            CancelResetCommand = new RelaisCommande(CloseResetDialog);
            ConfirmResetCommand = new RelaisCommandeParametre(
                _ => _ = ConfirmResetAsync(),
                _ => !_isResetting);

            _allUsers = _employeeService.GetAllEmployees();
            Users = new ObservableCollection<EmployeeListItem>(_allUsers);
        }

        #region Methods

        private void ApplyFilter()
        {
            if (SearchText != null)
            {
                var search = SearchText.Trim();

                var filtered = string.IsNullOrEmpty(search)
                ? _allUsers
                : _allUsers.Where(u =>
                    u.UserName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    u.RoleName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    u.DistrictsText.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

                Users.Clear();
                foreach (var user in filtered)
                {
                    Users.Add(user);
                }

            }
            else
            {
                Users.Clear();
                foreach (var user in _allUsers)
                {
                    Users.Add(user);
                }

            }
        }

        private void OpenResetDialog(EmployeeListItem user)
        {
            _resetTarget = user;
            OnPropertyChanged(nameof(ResetTargetName));
            ResetPassword = string.Empty;
            ResetPasswordConfirm = string.Empty;
            ResetError = string.Empty;
            IsResetDialogOpen = true;
        }

        private void CloseResetDialog()
        {
            IsResetDialogOpen = false;
            _resetTarget = null;
            ResetPassword = string.Empty;
            ResetPasswordConfirm = string.Empty;
            ResetError = string.Empty;
        }


        private async Task ConfirmResetAsync()
        {
            if (_isResetting || _resetTarget == null)
                return;

            ResetError = string.Empty;

            if (string.IsNullOrWhiteSpace(ResetPassword))
            {
                ResetError = "Password is required.";
                return;
            }

            if (!Validation.PasswordInputValide(ResetPassword))
            {
                ResetError =
                    $"Password must not contain whitespace and must not exceed {Validation.MaxPasswordLength} characters.";
                return;
            }

            if (ResetPassword != ResetPasswordConfirm)
            {
                ResetError = "Passwords do not match.";
                return;
            }

            try
            {
                _isResetting = true;

                var result = await _employeeService.ResetPasswordAsync(
                    _resetTarget.Id,
                    ResetPassword);

                if (result.Succeeded)
                {
                    CloseResetDialog();
                }
                else
                {
                    ResetError = string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception)
            {
                ResetError =
                    "An error occurred while resetting the password.";
            }
            finally
            {
                _isResetting = false;
            }
        }


        #endregion
    }
}
