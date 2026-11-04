
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class LoginVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly AuthService _authService;

        private bool _isLoggingIn = false;

        #endregion

        #region Inputs

        private string _nameInput = string.Empty;

        public string NameInput
        {
            get => _nameInput;
            set
            {
                if (_nameInput != value)
                {
                    _nameInput = value;
                    OnPropertyChanged(nameof(NameInput));

                    (LoginCommand as RelaisCommande)?
                        .RaiseCanExecuteChanged();
                }
            }
        }

        private string _pwdInput = string.Empty;

        public string PwdInput
        {
            get => _pwdInput;
            set
            {
                if (_pwdInput != value)
                {
                    _pwdInput = value;
                    OnPropertyChanged(nameof(PwdInput));

                    (LoginCommand as RelaisCommande)?
                        .RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand GoToCreateAccount { get; }
        public ICommand LoginCommand { get; }
        public ICommand QuitCommand { get; }

        #endregion

        #region Error Handling

        private string _errorMessage = string.Empty;

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;

                    OnPropertyChanged(nameof(ErrorMessage));
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError =>
            !string.IsNullOrWhiteSpace(ErrorMessage);

        #endregion

        #region Loading State

        public bool IsLoggingIn
        {
            get => _isLoggingIn;
            private set
            {
                if (_isLoggingIn != value)
                {
                    _isLoggingIn = value;

                    OnPropertyChanged(nameof(IsLoggingIn));

                    (LoginCommand as RelaisCommande)?
                        .RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region Constructor

        public LoginVM(INavigationService navigation, UserSession session, AuthService authService) : base(navigation)
        {
            _session = session;
            _authService = authService;

            LoginCommand = new RelaisCommande(
                () => _ = LoginAsync(),
                CanLogin
            );

            QuitCommand = new RelaisCommande(() =>
            {
                Application.Current.MainWindow?.Close();
            });

            GoToCreateAccount = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.CreateAccount);
            });
        }

        #endregion

        #region Login Logic

        private bool CanLogin()
        {
            return !IsLoggingIn
                && !string.IsNullOrWhiteSpace(NameInput)
                && !string.IsNullOrWhiteSpace(PwdInput);
        }

        private async Task LoginAsync()
        {
            if (!CanLogin())
                return;

            IsLoggingIn = true;
            ErrorMessage = string.Empty;

            try
            {
                User? user = await _authService.LoginAsync(
                    NameInput.Trim(),
                    PwdInput
                );

                if (user == null)
                {
                    ErrorMessage =
                        "Nom d'utilisateur ou mot de passe incorrect.";

                    return;
                }

                // Authentification réussie.
                // TODO : Conserver l'utilisateur dans
                // un service de session.
                // Enregistrer l'utilisateur connecté
                _session.Login(user);


                PwdInput = string.Empty;

                _navigation.NavigateTo(Pages.Dashboard);
            }
            catch (Exception)
            {
                ErrorMessage =
                    "Une erreur est survenue lors de la connexion.";
            }
            finally
            {
                IsLoggingIn = false;
            }
        }

        #endregion
    }
}
