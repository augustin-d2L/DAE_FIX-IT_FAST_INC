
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

    #endregion

    //Classe qui découle de l'interface ci-haut, et qui implémente l'action de créer/naviguer entre les différentes instances de l'application.
    //TODO:  Vérifier si cette forme de navigation entraine une création en boucle de nouvelles instances. Si oui, est-ce que GarbageCollector le ramasse ?????
    public class NavigationService(MainVM main, ITicketService ticketService) : INavigationService
    {
        private BaseVM? _currentView;

        private readonly MainVM _main;
        private readonly AuthService _authService;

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

        public NavigationService(
            MainVM main,
            AuthService authService)
        {
            _main = main;
            _authService = authService;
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
            CurrentView = new DashboardVM(this, _main, ticketService);

        }

        public void NavigateToX()
        {
            //CurrentView = new XVM(this, _main);
            throw new NotImplementedException("Navigation vers X n'est pas encore implémentée");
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
