using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class DashboardVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly ITicketService _ticketService;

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
                        _navigation.NavigateTo(Pages.TicketDetail, value.Id);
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
        public ICommand CreateAccountCommand { get; }

        #endregion

        #endregion

        public DashboardVM(INavigationService navigation, MainVM main, ITicketService ticketService, UserSession session) : base(navigation)
        {
            _session = session;

            _ticketService = ticketService;
            CreateTicketCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.CreateTicket);
            });

            LogoutCommand = new RelaisCommande(() =>
            {
                _session.Logout();
                _navigation.NavigateTo(Pages.Login);
            });
            OpenTicketCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is Ticket ticket)
                {
                    _navigation.NavigateTo(Pages.TicketDetail, ticket.Id);
                }
            });
            CreateAccountCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.CreateAccount);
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
