
using MainApp.Helpers.Commands;
using MainApp.Services;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class MainVM : BaseVM
    {
        #region Fields

        private readonly NavigationService _navigation;
        public UserSession Session { get; }

        #endregion

        #region Properties

        public BaseVM? CurrentView => _navigation.CurrentView;

        public ICommand GoToLoginCommand { get; }

        #endregion

        #region Constructor

        public MainVM(AuthService authService, UserSession session)
        {
            Session = session;

            _navigation = new NavigationService(
                this,
                authService
            );

            _navigation.CurrentViewChanged += () =>
            {
                OnPropertyChanged(nameof(CurrentView));
            };

            GoToLoginCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToLogin();
            });
            Session = session;
        }

        #endregion

        #region Methods

        public bool Close(bool promptToSave)
        {
            if (_navigation.CurrentView is LoginVM ||
                _navigation.CurrentView == null)
            {
                var result = MessageBox.Show(
                    "Voulez-vous enregistrer avant de quitter?",
                    "Quitter",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Cancel)
                    return false;

                if (result == MessageBoxResult.Yes)
                    return true;
            }

            return true;
        }

        #endregion
    }
}
