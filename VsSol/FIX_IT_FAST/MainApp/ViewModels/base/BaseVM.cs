using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;

namespace MainApp.ViewModels.@base
{
    /// <summary>
    /// Fournit une classe de base pour les modèles de vue prenant en charge la notification des modifications de
    /// propriétés.
    /// </summary>
    public abstract class BaseVM : INotifyPropertyChanged, IDisposable
    {
        protected readonly INavigationService _navigation;
        protected readonly ITranslateService _translateService;
        protected BaseVM(INavigationService navigation, ITranslateService translateService)
        {
            _navigation = navigation;
            _translateService = translateService;
            _translateService.LanguageChanged += HandleLanguageChanged;
        }

        private void HandleLanguageChanged()
        {
            OnPropertyChanged(string.Empty);
            OnLanguageChanged();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        protected virtual void OnLanguageChanged() { }

        protected string T(string key) => _translateService.T(key);

        public virtual void Dispose() => _translateService.LanguageChanged -= HandleLanguageChanged;

        protected async Task RunSafeAsync(Func<Task> action, string errorMessage)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                MessageBox.Show(errorMessage, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
