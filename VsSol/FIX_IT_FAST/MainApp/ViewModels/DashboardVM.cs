using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class DashboardVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;
        private readonly ITicketService _ticketService;
        private readonly MainVM _main;

        private IReadOnlyList<Ticket> _allTickets = [];
        private ObservableCollection<Ticket> _filteredTickets = [];

        public int CountTotal => _allTickets.Count;
        public int CountN1 => _allTickets.Count(t => t.Level == 1);
        public int CountN2 => _allTickets.Count(t => t.Level == 2);
        public int CountN3 => _allTickets.Count(t => t.Level == 3);
        private Ticket? _selectedTicket;

        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                if (_selectedTicket != value)
                {
                    _selectedTicket = value;
                    OnPropertyChanged(nameof(SelectedTicket));

                    if (value != null)
                    {
                        _navigation.NavigateToTicketDetail(value);
                    }
                }
            }
        }


        public ObservableCollection<Ticket> FilteredTickets
        {
            get => _filteredTickets;
            private set { _filteredTickets = value; }
        }

       

        #region Commands

        public ICommand CreateTicketCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenTicketCommand { get; }

        #endregion

        #endregion

        public DashboardVM(INavigationService navigation, MainVM main, ITicketService ticketService)
        {
            _navigation = navigation;

            _main = main;
            _ticketService = ticketService;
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
            OpenTicketCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is Ticket ticket)
                {
                    _navigation.NavigateToTicketDetail(ticket);
                }
            });

            LoadTickets();
        }


        public IReadOnlyList<Ticket> Tickets => _ticketService.GetAllTickets();

        private void LoadTickets()
        {
            _allTickets = _ticketService.GetAllTickets();
            FilteredTickets = new ObservableCollection<Ticket>(_allTickets);
        }


    }

}
