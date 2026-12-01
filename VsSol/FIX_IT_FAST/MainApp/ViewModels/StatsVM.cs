using MainApp.Helpers.Commands;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    //empty rn just to go to stats page
    public class StatsVM : BaseVM
    {
        private readonly UserSession _session;

        public ICommand GoToBackCommand { get; }

        public StatsVM(INavigationService navigation, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _session = session;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
        }
    }
}
