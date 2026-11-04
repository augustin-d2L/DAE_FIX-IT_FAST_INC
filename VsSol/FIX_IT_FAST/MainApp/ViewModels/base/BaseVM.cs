using MainApp.Services.navigation;
using System.ComponentModel;

namespace MainApp.ViewModels.@base
{
    /// <summary>
    /// Fournit une classe de base pour les modèles de vue prenant en charge la notification des modifications de
    /// propriétés.
    /// </summary>
    public abstract class BaseVM : INotifyPropertyChanged
    {
        protected readonly INavigationService _navigation;
        protected BaseVM(INavigationService navigation)
        {
            _navigation = navigation;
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
    }
}
