using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class CreateTicketVM : BaseVM
    {
        #region Fields

        private readonly INavigationService _navigation;

        public ObservableCollection<District> TicketTypes { get; }

        private readonly MainVM _main;

        private District _selectedItemProperty;

        public District SelectedItemProperty
        {
            get => _selectedItemProperty; 
            set
            {
                if (SelectedItemProperty != value)
                {
                    _selectedItemProperty = value;
                }
            }
        }


        #region Ticket Properties

        private string _ticketTitle = String.Empty;
        public string TicketTitle
        {
            get => _ticketTitle;
            set
            {
                if (SetProperty(ref _ticketTitle, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _ticketDescription = String.Empty;

        public string TicketDescription
        {
            get => _ticketDescription;
            set
            {
                if (SetProperty(ref _ticketDescription, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }


        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand CreateTicketCommand { get; }

        #endregion

        #endregion

        public CreateTicketVM(INavigationService navigation, MainVM main)
        {
            _navigation = navigation;

            _main = main;

            TicketTypes = new ObservableCollection<District> 
            { 
                new() { Id = 1, Name = "Aucune — résolu par N1" },
                new() { Id = 2, Name = "Serveurs" },
                new() { Id = 3, Name = "Réseaux / Télécommunication" },
                new() { Id = 4, Name = "Bases de données" },
                new() { Id = 5, Name = "Applicatifs" }
            };// a aller chercher en DB

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToDashboard();
            });
            CreateTicketCommand = new RelaisCommande(CreateTicket, CanCreateTicket);
        }

        private bool CanCreateTicket()//faire la validation des inputs
        {
            return !string.IsNullOrWhiteSpace(TicketTitle) && !string.IsNullOrWhiteSpace(TicketDescription);
        }
        private async void CreateTicket()//creer le ticket et mettre en DB
        {
            Ticket newTicket = new Ticket
            {
                Title = TicketTitle,
                Description = TicketDescription,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Level = 1,
                IsEdited = false,
                ClientId = -1,
                TicketStatusId = 1,
                TicketUrgencyId = 1,
                DistrictId = SelectedItemProperty?.Id // issues to parsse the distrcit
            };
            Console.WriteLine(newTicket);
            Notifier();
        }

        private void Notifier()
        {
            OnPropertyChanged(nameof(TicketTitle));
            OnPropertyChanged(nameof(TicketDescription));
            OnPropertyChanged(nameof(SelectedItemProperty));
        }
    }
}
