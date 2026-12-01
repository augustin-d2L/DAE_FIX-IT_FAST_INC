using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using MainApp.ViewModels.@base;
using System.Diagnostics;

namespace MainApp.Services.navigation
{
    
    public class NavigationService : INavigationService
    {

        private readonly IServiceProvider _provider;
        private readonly Dictionary<string, Type> _routes = [];
        private BaseVM? _currentView;

        public NavigationService(IServiceProvider provider)
        {
            _provider = provider;
        }

        public event Action? CurrentViewChanged;
        public event EventHandler<NavigationEventArgs>? Navigating;

        public BaseVM? CurrentView
        {
            get => _currentView;
            private set { _currentView = value; CurrentViewChanged?.Invoke(); }
        }



        public void AddPage<TViewModel>(string pageName) where TViewModel : BaseVM  => _routes[pageName] = typeof(TViewModel);

        public void NavigateTo(string pageName, object? parameter = null)
        {
            if (!_routes.TryGetValue(pageName, out var vmType))
            {
                throw new ArgumentException($"The page {pageName} does not exist");
            }

            Debug.WriteLine("navigating to {0}", pageName);

            var vm = (BaseVM)_provider.GetRequiredService(vmType);
           
             Navigating?.Invoke(this, new NavigationEventArgs
            {
                From = CurrentView?.GetType().Name ?? "None",
                To = pageName,
                Parameter = parameter
            });

            if (vm is INavigable navigable)
            {
                navigable.OnNavigatedTo(parameter);
            }
            var previousVM = CurrentView;
            CurrentView = vm;

            if (previousVM is not null && !ReferenceEquals(previousVM, vm))
            {
                previousVM.Dispose();
            }
        }

    }
}
