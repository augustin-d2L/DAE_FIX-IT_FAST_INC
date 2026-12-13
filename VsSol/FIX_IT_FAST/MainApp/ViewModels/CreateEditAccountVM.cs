
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class CreateEditAccountVM : BaseVM, INavigable
    {
        #region Fields

        private readonly UserSession _session;
        private readonly EmployeeService _employeeService;

        private District? _selectedDistrict;
        private Role? _selectedRole;

        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

        private int? _teamLeadLevel;
        private bool _isBusy;
        private bool _isLoadingRoles;

        private string? _editedUserId;

        private bool CanCreateAccount =>
            _session.HasPermission(Permission.MANAGE_EMPLOYEES);

        #endregion

        #region Properties

        // Rôles récupérés dynamiquement depuis AspNetRoles
        public ObservableCollection<Role> RolesList { get; } = new();

        // Niveaux disponibles pour le chef d'équipe
        public IReadOnlyList<int> LevelsList { get; } = new List<int>
        {
            1, 2, 3
        };

        // Rôle sélectionné dans la ComboBox
        public Role? SelectedRole
        {
            get => _selectedRole;
            set
            {
                if (SetProperty(ref _selectedRole, value))
                {
                    OnPropertyChanged(nameof(IsTeamLeadSelected));
                    OnPropertyChanged(nameof(IsN2Selected));
                    OnPropertyChanged(nameof(CanSave));


                    if (!IsTeamLeadSelected)
                    {
                        TeamLeadLevel = null;
                    }

                    if (!IsN2Selected)
                    {
                        SelectedDistrict = null;
                    }
                }
            }
        }

        // Afficher le niveau géré si le rôle est Chef d'équipe
        public bool IsTeamLeadSelected =>
            SelectedRole?.NormalizedName == "TEAM_LEAD";

        // Afficher le district si le rôle est N2
        public bool IsN2Selected =>
            SelectedRole?.Level == 2;

        // Districts disponibles
        public IReadOnlyList<District> DistrictsList { get; }

        public District? SelectedDistrict
        {
            get => _selectedDistrict;
            set => SetProperty(ref _selectedDistrict, value);
        }

        // Niveau géré par le chef d'équipe
        // Attention : pas encore enregistré dans la base de données
        public int? TeamLeadLevel
        {
            get => _teamLeadLevel;
            set => SetProperty(ref _teamLeadLevel, value);
        }

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetProperty(ref _phoneNumber, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError =>
            !string.IsNullOrWhiteSpace(ErrorMessage);

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    OnPropertyChanged(nameof(CanSave));
                }
            }
        }

        public bool IsLoadingRoles
        {
            get => _isLoadingRoles;
            private set
            {
                if (SetProperty(ref _isLoadingRoles, value))
                {
                    OnPropertyChanged(nameof(CanSave));
                }
            }
        }

        public bool CanSave =>
            !IsBusy &&
            !IsLoadingRoles &&
            SelectedRole != null;

        public bool IsEditMode => _editedUserId != null;

        #endregion

        #region Commands

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        #region Constructor

        public CreateEditAccountVM(
            INavigationService navigation,
            EmployeeService employeeService,
            UserSession userSession,
            IDisctrictService districtService,
            ITranslateService translateService)
            : base(navigation, translateService)
        {
            _employeeService = employeeService;
            _session = userSession;

            DistrictsList = districtService.GetAllDistricts();

            SaveCommand = new RelaisCommande(
                () => _ = IsEditMode ? UpdateAccountAsync() : CreateAccountAsync(),
                () => !IsBusy
            );

            CancelCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Employees);
            });

        }

        #endregion

        #region Creating Mode

        private async Task CreateAccountAsync()
        {
            if (IsBusy || IsLoadingRoles)
            {
                return;
            }

            // Vérifier les permissions
            if (!CanCreateAccount)
            {
                MessageBox.Show(
                    "Vous n'avez pas la permission de créer un compte.",
                    "Permission refusée",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            ErrorMessage = string.Empty;

            // Vérifier les champs obligatoires
            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                SelectedRole == null)
            {
                ErrorMessage =
                    "Veuillez remplir tous les champs obligatoires.";

                return;
            }
            if (!Validation.UsernameValide(UserName))
            {
                ErrorMessage = "Invalid username. Whitespace is not allowed.";
                return;
            }

            if (!Validation.EmailValide(Email))
            {
                ErrorMessage = "Please enter a valid email address.";
                return;
            }

            if (!Validation.PasswordInputValide(Password))
            {
                ErrorMessage =
                    $"Password must not contain whitespace and must not exceed {Validation.MaxPasswordLength} characters.";
                return;
            }
            // Vérifier la confirmation du mot de passe
            if (Password != ConfirmPassword)
            {
                ErrorMessage =
                    "Les mots de passe ne correspondent pas.";

                return;
            }

            // Vérifier que le rôle sélectionné existe
            // dans la liste chargée depuis la base
            if (!RolesList.Any(r => r.Id == SelectedRole.Id))
            {
                ErrorMessage =
                    "Le rôle sélectionné est invalide.";

                return;
            }

            try
            {
                IsBusy = true;

                // Création du compte avec l'ID du rôle
                var result = await _employeeService.CreateEmployeeAsync(
                    UserName,
                    Email,
                    Password,
                    SelectedRole.Id,
                    PhoneNumber,
                    IsN2Selected ? SelectedDistrict : null
                );

                if (result.Succeeded)
                {
                    string roleName =
                        SelectedRole.Name ?? "Inconnu";

                    Password = string.Empty;
                    ConfirmPassword = string.Empty;

                    MessageBox.Show(
                        $"Le compte a été créé avec le rôle {roleName}.",
                        "Création réussie",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Retour à la liste des employés
                    _navigation.NavigateTo(Pages.Employees);
                }
                else
                {
                    ErrorMessage = string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description)
                    );
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Une erreur est survenue pendant la création du compte : "
                    + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Editing Mode

        private async Task UpdateAccountAsync()
        {
            if (IsBusy || IsLoadingRoles || _editedUserId == null)
            {
                return;
            }

            if (!CanCreateAccount)
            {
                MessageBox.Show(
                    "Vous n'avez pas la permission de modifier un compte.",
                    "Permission refusée",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                SelectedRole == null)
            {
                ErrorMessage =
                    "Veuillez remplir tous les champs obligatoires.";

                return;
            }
            if (!Validation.UsernameValide(UserName))
            {
                ErrorMessage = "Invalid username. Whitespace is not allowed.";
                return;
            }

            if (!Validation.EmailValide(Email))
            {
                ErrorMessage = "Please enter a valid email address.";
                return;
            }

            try
            {
                IsBusy = true;

                var result = await _employeeService.UpdateEmployeeAsync(
                    _editedUserId,
                    UserName,
                    Email,
                    SelectedRole.Id,
                    PhoneNumber,
                    IsN2Selected ? SelectedDistrict : null
                );

                if (result.Succeeded)
                {
                    MessageBox.Show(
                        "Le compte a été modifié.",
                        "Modification réussie",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    _navigation.NavigateTo(Pages.Employees);
                }
                else
                {
                    ErrorMessage = string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description)
                    );
                }
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Une erreur est survenue pendant la modification du compte : "
                    + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Navigation / Load

        void INavigable.OnNavigatedTo(object? parameter)
        {
            _editedUserId = (parameter as EmployeeListItem)?.Id;
            OnPropertyChanged(nameof(IsEditMode));

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            await LoadRolesAsync();

            if (IsEditMode)
            {
                await LoadEmployeeAsync(_editedUserId!);
            }
        }

        private async Task LoadRolesAsync()
        {
            try
            {
                IsLoadingRoles = true;
                ErrorMessage = string.Empty;

                var roles = await _employeeService.GetAllRolesAsync();

                RolesList.Clear();

                foreach (var role in roles)
                {
                    RolesList.Add(role);
                }

                if (RolesList.Count == 0)
                {
                    ErrorMessage =
                        "Aucun rôle disponible dans la base de données.";
                    return;
                }

                // Sélectionner le premier rôle disponible
                SelectedRole = RolesList.FirstOrDefault();
                OnPropertyChanged(nameof(CanSave));
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Impossible de charger les rôles : " + ex.Message;
            }
            finally
            {
                IsLoadingRoles = false;
            }
        }

        private async Task LoadEmployeeAsync(string userId)
        {
            try
            {
                IsBusy = true;

                var user = await _employeeService.GetEmployeeByIdAsync(userId);

                if (user == null)
                {
                    ErrorMessage = "Employé introuvable.";
                    return;
                }

                UserName = user.UserName ?? string.Empty;
                Email = user.Email ?? string.Empty;
                PhoneNumber = user.PhoneNumber ?? string.Empty;

                // rôle avant le district, sinon SelectedRole le remet à null
                SelectedRole = RolesList.FirstOrDefault(r => r.Id == user.RoleId);

                if (IsN2Selected)
                {
                    SelectedDistrict = DistrictsList.FirstOrDefault(d => user.Districts.Any(ud => ud.Id == d.Id));
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Impossible de charger l'employé : " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion
    }
}
