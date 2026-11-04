using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TicketDetailVM : NavigableVM<int>
    {
        #region Fields

        #region Commands

        public ICommand GoToBackCommand { get; }

        #endregion

        #endregion

        public TicketDetailVM(INavigationService navigation) : base(navigation)
        {

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Dashboard);
            });
        }

        protected override void OnNavigatedTo(int ticketId)
        {
            Debug.WriteLine($"Navigated to TicketDetailVM with ticketId: {ticketId}");
            // var ticket = _ticketService.GetTicketById(ticketId);

        }


    }
}
