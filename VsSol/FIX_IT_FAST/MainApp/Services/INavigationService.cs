using MainApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace MainApp.Services
{
    #region Interface de Navigation 

    //Une interface définit un contrat.
    //Tout class, record ou struct qui implémente ce contrat doit fournir une implémentation des membres définis dans l’interface.
    public interface INavigationService
    {
        BaseVM CurrentView { get; }
        
        void NavigateToLogin();
        
        void NavigateToMainWindow();
        void NavigateToDashboard();
        void NavigateToCreateTicket();

        void NavigateToX();
    }

    #endregion

    //Classe qui découle de l'interface ci-haut, et qui implémente l'action de créer/naviguer entre les différentes instances de l'application.
    //TODO:  Vérifier si cette forme de navigation entraine une création en boucle de nouvelles instances. Si oui, est-ce que GarbageCollector le ramasse ?????
    public class NavigationService : INavigationService
    {
        private BaseVM? _currentView;

        private readonly MainVM _main;
        private readonly IDisctrictService _districtService;
        private readonly ITicketUrgencyService _ticketUrgencyService;
        private readonly ITicketService _ticketService;

        public BaseVM? CurrentView
        {
            get => _currentView;
            private set
            {
                _currentView = value;
                CurrentViewChanged?.Invoke(); //Un peu comme NotifyPropertyChanged, notifie que changement dans la CurrentView.
            }
        }

        public event Action? CurrentViewChanged;

        public NavigationService(MainVM main, IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService, ITicketService ticketService)
        {
            _main = main;
            _districtService = districtService;
            _ticketUrgencyService = ticketUrgencyService;
            _ticketService = ticketService;
        }

        //Toujours ajouter le lien VM --> View dans App.xaml.cs après la création d'une méthode de navigation 
        #region Méthodes distinctes pour chaque nouvelle navigation liée à un VM et à une vue


        public void NavigateToLogin()
        {
            CurrentView = new LoginVM(this, _main);
        }

        public void NavigateToMainWindow()
        {
            //Restart completely TODO le faire en effacant old MainVM ?
            CurrentView = null;

        }
        public void NavigateToDashboard()
        {
            CurrentView = new DashboardVM(this, _main);

        }

        public void NavigateToX()
        {
            //CurrentView = new XVM(this, _main);
            throw new NotImplementedException("Navigation vers X n'est pas encore implémentée");
        }

        public void NavigateToCreateTicket()
        {
            CurrentView = new CreateTicketVM(this, _main, _districtService, _ticketUrgencyService, _ticketService);
        }
        #endregion
    }
}
