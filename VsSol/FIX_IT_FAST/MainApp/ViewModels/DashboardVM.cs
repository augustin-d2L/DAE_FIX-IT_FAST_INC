using MainApp.Helpers.Commands;
using MainApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class DashboardVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;

        private readonly MainVM _main;

        #region Commands

        public ICommand CreateTicketCommand { get; }
        public ICommand LogoutCommand { get; }

        #endregion

        #endregion

        public DashboardVM(INavigationService navigation, MainVM main)
        {
            _navigation = navigation;

            _main = main;
            CreateTicketCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToCreateTicket();
            });

            LogoutCommand = new RelaisCommande(() =>
            {
                MessageBox.Show("Logout logic not implemented yet.");
                    //main.User = null
                _navigation.NavigateToLogin();
            });
        }


    }

}
