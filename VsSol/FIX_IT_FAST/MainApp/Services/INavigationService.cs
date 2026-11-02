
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

    public class NavigationService : INavigationService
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
            CurrentView = new DashboardVM(
                this,
                _main
            );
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
