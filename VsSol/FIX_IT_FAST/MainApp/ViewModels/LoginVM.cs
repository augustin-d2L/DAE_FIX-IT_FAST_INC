
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class LoginVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly MainVM _main;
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

        public LoginVM(
            INavigationService navigation,
            MainVM main,
            AuthService authService)
        {
            _navigation = navigation;
            _main = main;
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
                // TODO : Naviguer vers la page de création
                // de compte lorsque celle-ci sera disponible.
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
                _main.Session.Login(user);


                PwdInput = string.Empty;

                _navigation.NavigateToDashboard();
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
