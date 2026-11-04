
using MainApp.Models;
using MainApp.ViewModels;
using System;

namespace MainApp.Services
{
    public interface INavigationService
    {
        BaseVM? CurrentView { get; }

        void NavigateToLogin();
        void NavigateToMainWindow();
        void NavigateToDashboard();
        void NavigateToCreateTicket();
        void NavigateToX();
        void NavigateToTicketDetail(Ticket ticket);
    }

    //Classe qui découle de l'interface ci-haut, et qui implémente l'action de créer/naviguer entre les différentes instances de l'application.
    //TODO:  Vérifier si cette forme de navigation entraine une création en boucle de nouvelles instances. Si oui, est-ce que GarbageCollector le ramasse ?????
    public class NavigationService : INavigationService
    {
        private BaseVM? _currentView;

        private readonly MainVM _main;
        private readonly AuthService _authService;
        private readonly IDisctrictService _districtService;
        private readonly ITicketUrgencyService _ticketUrgencyService;
        private readonly ITicketService _ticketService;

        public BaseVM? CurrentView
        {
            get => _currentView;
            private set
            {
                _currentView = value;
                CurrentViewChanged?.Invoke();
            }
        }

        public event Action? CurrentViewChanged;

        public NavigationService(MainVM main, AuthService authService, IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService, ITicketService ticketService)
        {
            _main = main;
            _districtService = districtService;
             _authService = authService;
            _ticketUrgencyService = ticketUrgencyService;
            _ticketService = ticketService;
        }
        public void NavigateToTicketDetail(Ticket ticket)
        {
            CurrentView = new TicketDetailVM(
                this,
                _main,
                ticket
            );
        }
        //Toujours ajouter le lien VM --> View dans App.xaml.cs après la création d'une méthode de navigation 
        #region Méthodes distinctes pour chaque nouvelle navigation liée à un VM et à une vue


        public void NavigateToLogin()
        {
            CurrentView = new LoginVM(
                this,
                _main,
                _authService
            );
        }

        public void NavigateToMainWindow()
        {
            CurrentView = null;
        }

        public void NavigateToDashboard()
        {
            CurrentView = new DashboardVM(this, _main, _ticketService);
        }

        public void NavigateToCreateTicket()
        {
                        CurrentView = new CreateTicketVM(this, _main, _districtService, _ticketUrgencyService, _ticketService);
        }

        public void NavigateToX()
        {
            throw new NotImplementedException(
                "Navigation vers X non implémentée."
            );
        }
        #endregion
    }
}
