using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class LoginVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;

        private readonly MainVM _main;

        #region Inputs

        private string _nameInput;
        public string NameInput
        {
            get => _nameInput;
            set
            {
                if (_nameInput != value)
                {
                    _nameInput = value;
                    OnPropertyChanged(nameof(NameInput));
                    (LoginCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _pwdInput;
        public string PwdInput
        {
            get => _pwdInput;
            set
            {
                if (_pwdInput != value)
                {
                    _pwdInput = value;
                    OnPropertyChanged(nameof(PwdInput));
                    (LoginCommand as RelaisCommande)?.RaiseCanExecuteChanged();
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

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        #endregion

        #endregion

        public LoginVM(INavigationService navigation, MainVM main)
        {
            _navigation = navigation;

            _main = main;
            LoginCommand = new RelaisCommande(Login, CanLogin);
            
            QuitCommand = new RelaisCommande(() =>
            {
                Application.Current.MainWindow?.Close();
            });

            GoToCreateAccount = new RelaisCommande(() =>
            {
                _navigation.NavigateToDashboard();
            });

        }

        #region Login Logic

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(NameInput)
                && !string.IsNullOrWhiteSpace(PwdInput);
        }

        private void Login()
        {
            MessageBox.Show($"Login not implemented yet. Going to dashboard without verification.");
            _navigation.NavigateToDashboard();
        }

        #endregion
    }
}