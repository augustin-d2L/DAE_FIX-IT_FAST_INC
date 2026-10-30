using MainApp.Helpers.Commands;
using MainApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class CreateTicketVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;

        private readonly MainVM _main;

        #region Ticket Properties

        private string _ticketTitle;
        public string TicketTitle
        {
            get => _ticketTitle; 
            set { _ticketTitle = value; }
        }


        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        #endregion

        public CreateTicketVM(INavigationService navigation, MainVM main)
        {
            _navigation = navigation;

            _main = main;
            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToDashboard();
            });
        }


    }
}
