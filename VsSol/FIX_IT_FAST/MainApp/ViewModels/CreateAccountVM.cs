
using MainApp.Constants;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Text;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class CreateAccountVM : BaseVM
    {
        #region Fields

        private bool CanCreateAccount => _session.HasPermission(Permission.MANAGE_EMPLOYEES);
        private readonly UserSession _session;
        private readonly EmployeeService _employeeService;
        private District? _selectedDistrict;

        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;
        private string _selectedRole = AppRoles.N1;
        private int? _teamLeadLevel;
        private bool _isBusy;

        #endregion

        #region Properties

        // Liste des rôles disponibles (ComboBox Role)
        public IReadOnlyList<string> RolesList { get; } = AppRoles.All;

        // Niveaux gérés par un chef d'équipe (ComboBox Managed level)
        public IReadOnlyList<int> LevelsList { get; } = [1, 2, 3];

        //TODO: pas encore sauvegardé, User a pas de colonne pour le niveau géré
        public int? TeamLeadLevel
        {
            get => _teamLeadLevel;
            set => SetProperty(ref _teamLeadLevel, value);
        }

        // Rôle sélectionné
        public string SelectedRole
        {
            get => _selectedRole;
            set
            {
                if (SetProperty(ref _selectedRole, value))
                {
                    OnPropertyChanged(nameof(IsTeamLeadSelected));
                    OnPropertyChanged(nameof(IsN2Selected));
                    if (!IsTeamLeadSelected)
                        TeamLeadLevel = null;
                    if (!IsN2Selected)
                        SelectedDistrict = null;
                }
            }
        }

        // show managed level if team lead only
        public bool IsTeamLeadSelected => SelectedRole == AppRoles.ChefEquipe;

        // show specialisation if n2 obly
        public bool IsN2Selected => SelectedRole == AppRoles.N2;

        public IReadOnlyList<District> DistrictsList { get; }

        public District? SelectedDistrict
        {
            get => _selectedDistrict;
            set => SetProperty(ref _selectedDistrict, value);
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
                    OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public bool IsBusy
        {
            get => _isBusy;
            private set => SetProperty(ref _isBusy, value);
        }

        #endregion

        #region Commands

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        public CreateAccountVM(INavigationService navigation, EmployeeService employeeService, UserSession userSession, IDisctrictService districtService)
            : base(navigation)
        {
            _employeeService = employeeService;
            _session = userSession;
            DistrictsList = districtService.GetAllDistricts();

            SaveCommand = new RelaisCommande(
                () => _ = CreateAccountAsync(),
                () => !IsBusy
            );

            CancelCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Employees);
            });
        }

        private async Task CreateAccountAsync()
        {
            if (IsBusy)
                return;

            if (!CanCreateAccount)
            {
                MessageBox.Show("You don't have permission to create an account.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ErrorMessage = string.Empty;

            // Vérification des champs obligatoires
            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(SelectedRole))
            {
                ErrorMessage = "Veuillez remplir tous les champs obligatoires.";
                return;
            }

            // Vérification des mots de passe
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Les mots de passe ne correspondent pas.";
                return;
            }

            try
            {
                IsBusy = true;

                // Création du compte avec le rôle sélectionné
                var result = await _employeeService.CreateEmployeeAsync(
                    UserName.Trim(),
                    Email.Trim(),
                    Password,
                    SelectedRole,
                    PhoneNumber,
                    IsN2Selected ? SelectedDistrict : null
                );

                if (result.Succeeded)
                {
                    Password = string.Empty;
                    ConfirmPassword = string.Empty;

                    MessageBox.Show(
                        $"Le compte a été créé avec le rôle {SelectedRole}.",
                        "Création réussie",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Retour à la liste des employés (admin)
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
            catch (Exception)
            {
                ErrorMessage = "Une erreur est survenue pendant la création du compte.";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }


}

