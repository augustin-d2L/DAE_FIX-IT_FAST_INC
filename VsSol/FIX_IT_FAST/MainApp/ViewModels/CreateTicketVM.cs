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
        private readonly IDisctrictService _districtService;
        private readonly ITicketUrgencyService _ticketUrgencyService;

        public IReadOnlyList<District> DistrictsList { get; }
        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }

        private readonly MainVM _main;

        private District _selectedDistrict;

        public District SelectedDistrict
        {
            get => _selectedDistrict; 
            set
            {
                if (SetProperty(ref _selectedDistrict, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        private TicketUrgency _selectedUrgency;

        public TicketUrgency SelectedUrgency
        {
            get => _selectedUrgency; 
            set
            {
                if (SetProperty(ref _selectedUrgency, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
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

        public CreateTicketVM(INavigationService navigation, MainVM main, IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService)
        {
            _navigation = navigation;
            _main = main;
            _districtService = districtService;
            _ticketUrgencyService = ticketUrgencyService;

            DistrictsList = _districtService.GetAllDistricts();
            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateToDashboard();
            });
            CreateTicketCommand = new RelaisCommande(CreateTicket, CanCreateTicket);
        }

        private bool CanCreateTicket()
        {
            return 
                !string.IsNullOrWhiteSpace(TicketTitle) && 
                !string.IsNullOrWhiteSpace(TicketDescription) && 
                SelectedDistrict != null && 
                SelectedUrgency != null;
        }
        private async void CreateTicket()//creer le ticket et mettre en DB
        {
            Ticket newTicket = new Ticket
            {
                Title = TicketTitle,
                Description = TicketDescription,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Level = 1, //demander ce que c'est
                IsEdited = false,

                ClientId = -1,
                TicketStatusId = 1, //Ouvert -- a la creation logique //dans l'idéal changer à terme chercher en DB
                TicketUrgencyId = SelectedUrgency.Id,
                DistrictId = SelectedDistrict.Id
            };
            Console.WriteLine(newTicket);
            Notifier();

            //retour dashboard avec message de confirmation
        }

        private void Notifier()
        {
            OnPropertyChanged(nameof(TicketTitle));
            OnPropertyChanged(nameof(TicketDescription));
            OnPropertyChanged(nameof(SelectedDistrict));
        }
    }
}
