
using MainApp.Constants;
using MainApp.Helpers.Commands;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class CreateAccountVM : BaseVM
    {
        #region Fields

        private readonly EmployeeService _employeeService;

        private string _userName = string.Empty;
        private string _email = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _message = string.Empty;
        private string _selectedRole = AppRoles.N1;
        private bool _isCreating;

        #endregion

        #region Properties

        // Liste des rôles disponibles
        public IReadOnlyList<string> Roles { get; } = AppRoles.All;

        // Rôle sélectionné
        public string SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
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

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public bool IsCreating
        {
            get => _isCreating;
            private set => SetProperty(ref _isCreating, value);
        }

        #endregion

        #region Commands

        public ICommand CreateAccountCommand { get; }
        public ICommand GoToX { get; }

        #endregion

        public CreateAccountVM(
            INavigationService navigation,
            EmployeeService employeeService)
            : base(navigation)
        {
            _employeeService = employeeService;

            CreateAccountCommand = new RelaisCommande(
                () => _ = CreateAccountAsync(),
                () => !IsCreating
            );

            GoToX = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Dashboard);
            });
        }

        private async Task CreateAccountAsync()
        {
            if (IsCreating)
                return;

            Message = string.Empty;

            // Vérification des champs obligatoires
            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(SelectedRole))
            {
                Message = "Veuillez remplir tous les champs obligatoires.";
                return;
            }

            // Vérification des mots de passe
            if (Password != ConfirmPassword)
            {
                Message = "Les mots de passe ne correspondent pas.";
                return;
            }

            try
            {
                IsCreating = true;

                // Création du compte avec le rôle sélectionné
                var result = await _employeeService.CreateEmployeeAsync(
                    UserName.Trim(),
                    Email.Trim(),
                    Password,
                    SelectedRole,
                    PhoneNumber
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

                    // Retour au Dashboard
                    _navigation.NavigateTo(Pages.Dashboard);
                }
                else
                {
                    Message = string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description)
                    );
                }
            }
            catch (Exception)
            {
                Message = "Une erreur est survenue pendant la création du compte.";
            }
            finally
            {
                IsCreating = false;
            }
        }
    }
}
