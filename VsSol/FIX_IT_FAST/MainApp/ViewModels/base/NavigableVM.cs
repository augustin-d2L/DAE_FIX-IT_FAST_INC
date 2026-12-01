using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;

namespace MainApp.ViewModels.@base
{
    /// <summary>
    /// Fournit une base pour les modèles de vue prenant en charge la navigation avec un paramètre fortement typé.
    /// </summary>
    /// <typeparam name="TParameter">Type du paramètre transmis lors de la navigation.</typeparam>
    public abstract class NavigableVM<TParameter>(INavigationService navigation, ITranslateService translateService) : BaseVM(navigation, translateService), INavigable
    {
        void INavigable.OnNavigatedTo(object? parameter)
        {
            if (parameter is TParameter typed)
                OnNavigatedTo(typed);
            else
                throw new ArgumentException($"{GetType().Name} attend un {typeof(TParameter).Name}, " + $"reçu : {parameter?.GetType().Name ?? "null"}.");
        }

        protected abstract void OnNavigatedTo(TParameter parameter);
    }
}