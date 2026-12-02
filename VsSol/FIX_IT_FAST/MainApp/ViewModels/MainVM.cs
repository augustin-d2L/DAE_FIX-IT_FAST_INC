
using MainApp.Helpers.Commands;
using MainApp.Services;
using MainApp.Services.Interfaces;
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
        public MainVM(INavigationService navigationService, UserSession session, ITranslateService translateService) : base(navigationService, translateService)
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

        // wallboard: on ferme pas (alt+f4), faut sortir avec ctrl+shift+q avant
        public bool Close(bool promptToSave)
            => CurrentView is not WallboardVM;

        #endregion
    }
}
