using MainApp.ViewModels.@base;
using System;
using System.IO.Packaging;

namespace MainApp.Services.navigation
{
    public interface INavigationService
    {
        BaseVM? CurrentView { get; }
        event Action? CurrentViewChanged;
        event EventHandler<NavigationEventArgs>? Navigating;

        void AddPage<TViewModel>(string pageName) where TViewModel : BaseVM;
        void NavigateTo(string pageName, object? parameter = null);

    }

}
