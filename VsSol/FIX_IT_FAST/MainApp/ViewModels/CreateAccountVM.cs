using MainApp.Helpers.Commands;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class CreateAccountVM : BaseVM
    {
        #region Fields

        #region Commands

        public ICommand GoToX { get; }

        #endregion

        #endregion

        public CreateAccountVM(INavigationService navigation) : base(navigation)
        {

            GoToX = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Dashboard);
            });
        }


    }
}
