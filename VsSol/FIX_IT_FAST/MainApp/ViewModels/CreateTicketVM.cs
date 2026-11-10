using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using System.Windows;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;

namespace MainApp.ViewModels
{
    internal class CreateTicketVM : BaseVM
    {
        #region Fields
        private readonly UserSession _session;
        private readonly IDisctrictService _districtService;
        private readonly ITicketUrgencyService _ticketUrgencyService;
        private readonly ITicketService _ticketService;
        private bool PermissionCanCreateTicket => _session.HasPermission(Permission.CREATE_TICKET);

        public IReadOnlyList<District> DistrictsList { get; }
        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }


        #region Functional Properties

        private bool _isBusy;

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if(SetProperty(ref _isBusy, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }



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

        #endregion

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

        public CreateTicketVM(UserSession session, INavigationService navigation, IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService, ITicketService ticketService) :base(navigation)
        {
            _districtService = districtService;
            _ticketUrgencyService = ticketUrgencyService;
            _ticketService = ticketService;
            _session = session;

            DistrictsList = _districtService.GetAllDistricts();
            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();

            CreateTicketCommand = new RelaisCommande(CreateTicket, CanCreateTicket);

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(_session.HomePage);
            });
        }

        #region Command Methods

        private bool CanCreateTicket()
        {
            return 
                !IsBusy &&
                !string.IsNullOrWhiteSpace(TicketTitle) && 
                !string.IsNullOrWhiteSpace(TicketDescription) && 
                SelectedDistrict != null && 
                SelectedUrgency != null;
        }
        private async void CreateTicket()//creer le ticket et mettre en DB
        {
            if(!PermissionCanCreateTicket)
            {
                MessageBox.Show("You don't have permission to create a ticket.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            IsBusy = true;
            try
            {
                Ticket newTicket = new Ticket
                {
                    Title = TicketTitle,
                    Description = TicketDescription,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    Level = 1, //demander ce que c'est
                    IsEdited = false,

                    ClientId = 1,//a modifier au prochain sprint
                    TicketStatusId = 1, //Ouvert -- a la creation logique //dans l'idéal changer à terme chercher en DB
                    TicketUrgencyId = SelectedUrgency.Id,
                    DistrictId = SelectedDistrict.Id,
                    User = _session.CurrentUser
                };

                bool success = await _ticketService.CreateTicketAsync(newTicket);
                if (success)
                {
                    MessageBox.Show("Ticket created.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    ResetForm();
                    _navigation.NavigateTo(_session.HomePage);
                }
                else
                {
                    MessageBox.Show("The ticket could not be created.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(
                        "Can't reach the database. Try again in a moment.",
                        "Error", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Error
                    );
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Private Methods

        private void Notifier()
        {
            OnPropertyChanged(nameof(TicketTitle));
            OnPropertyChanged(nameof(TicketDescription));
            OnPropertyChanged(nameof(SelectedDistrict));
        }

        private void ResetForm()
        {
            TicketTitle = string.Empty;
            TicketDescription = string.Empty;
            SelectedDistrict = null;
            SelectedUrgency = null;
            Notifier();
        }

        #endregion
    }
}
