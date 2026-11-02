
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
    }

    //Classe qui découle de l'interface ci-haut, et qui implémente l'action de créer/naviguer entre les différentes instances de l'application.
    //TODO:  Vérifier si cette forme de navigation entraine une création en boucle de nouvelles instances. Si oui, est-ce que GarbageCollector le ramasse ?????
    public class NavigationService : INavigationService
    {
        private BaseVM? _currentView;

        private readonly MainVM _main;
        private readonly AuthService _authService;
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

        public NavigationService(MainVM main,AuthService authService, ITicketService ticketService)
        {
            _main = main;
            _authService = authService;
            _ticketService = ticketService;
        }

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
            CurrentView = new CreateTicketVM(
                this,
                _main
            );
        }

        public void NavigateToX()
        {
            throw new NotImplementedException(
                "Navigation vers X non implémentée."
            );
        }
    }
}
