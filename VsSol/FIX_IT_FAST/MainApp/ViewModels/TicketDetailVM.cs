
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using System;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TicketDetailVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly MainVM _main;

        public Ticket Ticket { get; }

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        public TicketDetailVM(
            INavigationService navigation,
            MainVM main,
            Ticket ticket)
        {
            _navigation = navigation;
            _main = main;

            Ticket = ticket
                ?? throw new ArgumentNullException(nameof(ticket));

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToDashboard();
            });
        }
    }
}
