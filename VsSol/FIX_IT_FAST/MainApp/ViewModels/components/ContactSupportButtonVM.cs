using MainApp.Helpers.Commands;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Windows.Input;

namespace MainApp.ViewModels.components
{
    internal class ContactSupportButtonVM : BaseVM
    {
        public ICommand ContactCommand { get; }

        public ContactSupportButtonVM(INavigationService navigation, ITranslateService translateService) : base(navigation, translateService)
        {
            ContactCommand = new RelaisCommande(GoToContact);
        }

        private void GoToContact()
        {
            _navigation.NavigateTo(Pages.ContactSupport);
        }


    }
}
