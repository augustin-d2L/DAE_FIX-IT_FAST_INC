using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class CreateAccountVM : BaseVM
    {
        #region Fields

        private bool CanCreateAccount => _session.HasPermission(Permission.MANAGE_EMPLOYEES);
        private readonly UserSession _session;
        #region Commands

        public ICommand GoToX { get; }

        #endregion

        #endregion

        public CreateAccountVM(INavigationService navigation, UserSession userSession) : base(navigation)
        {

            GoToX = new RelaisCommande(NavigateToHomePage);
        }

        private void NavigateToHomePage()
        {
            _navigation.NavigateTo(_session.HomePage);
        }

        public void CreateAccount()
        {
            if (!CanCreateAccount)
            {

                MessageBox.Show("You don't have permission to create an account.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            return;
        }
        // Logic to create an account goes here
    }


}

