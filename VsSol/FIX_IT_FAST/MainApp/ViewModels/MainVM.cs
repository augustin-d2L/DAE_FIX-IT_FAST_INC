using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class MainVM : BaseVM
    {

        #region Properties

        #region Functional Properties

        private NavigationService _navigation;
        public BaseVM CurrentView => _navigation.CurrentView;

        #endregion

        #region Project Properties

        #endregion

        public ICommand GoToLoginCommand { get; }

        #endregion

        public MainVM(IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService, ITicketService ticketService)
        {

            _navigation = new NavigationService(this, districtService, ticketUrgencyService, ticketService);

            _navigation.CurrentViewChanged += () =>
                OnPropertyChanged(nameof(CurrentView));
           
            GoToLoginCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToLogin();
            });

        }

        public bool Close(bool promptToSave)
        {
            if (_navigation.CurrentView is LoginVM || _navigation.CurrentView == null)
            {
                var result = MessageBox.Show(
               "Voulez-vous enregistrer avant de quitter?",
               "Quitter",
               MessageBoxButton.YesNoCancel,
               MessageBoxImage.Warning);

                if (result == MessageBoxResult.Cancel)
                    return false;

                if (result == MessageBoxResult.Yes)
                    //close (nothing to do /save for now)
                    return true;
            }

            return true;
        }

    
    }
}