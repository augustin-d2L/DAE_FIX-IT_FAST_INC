
using MainApp.Helpers.Commands;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class MainVM : BaseVM
    {
        #region Fields

        public UserSession Session { get; }

        #endregion

        #region Properties

        public BaseVM? CurrentView => _navigation.CurrentView;

        public ICommand GoToLoginCommand { get; }

        #endregion

        #region Constructor

        //authService, userSession, districtService, ticketUrgencyService, ticketService
        public MainVM(INavigationService navigationService, UserSession session) : base(navigationService)
        {

            _navigation.CurrentViewChanged += () =>
            {
                OnPropertyChanged(nameof(CurrentView));
            };

            GoToLoginCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Login);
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
