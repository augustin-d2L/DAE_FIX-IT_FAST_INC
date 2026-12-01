using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using MainApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Mail;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class CreateTicketVM : BaseVM
    {
        #region Fields
        private readonly UserSession _session;
        private readonly IDisctrictService _districtService;
        private readonly ITicketUrgencyService _ticketUrgencyService;
        private readonly ITicketService _ticketService;
        private readonly IClientService _clientService;
        private readonly ICompanyService _companyService;
        private bool PermissionCanCreateTicket => _session.HasPermission(Permission.CREATE_TICKET);

        public IReadOnlyList<District> DistrictsList { get; }
        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }
        public IReadOnlyList<Client> ClientsListResult { get; private set; } = new List<Client>();
        public IReadOnlyList<Company> CompaniesList { get; }


        #region Functional Properties

        private bool _isCreatingTicket;

        public bool IsCreatingTicket
        {
            get => _isCreatingTicket;
            set
            {
                if (SetProperty(ref _isCreatingTicket, value))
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

        private Client _selectedClient;

        public Client SelectedClient
        {
            get => _selectedClient;
            set
            {
                if (SetProperty(ref _selectedClient, value))
                {
                    (CreateTicketCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region Create Client Properties

        private string _newClientName;

        public string NewClientName
        {
            get => _newClientName; 
            set
            {
                if (SetProperty(ref _newClientName, value))
                {
                    (CreateClientCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _newClientEmail;

        public string NewClientEmail
        {
            get => _newClientEmail; 
            set
            {
                if(SetProperty(ref _newClientEmail, value))
                {
                    (CreateClientCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                }
            }
        }

        private Company _selectedCompany;

        public Company SelectedCompany
        {
            get => _selectedCompany;
            set
            {
                if (SetProperty(ref _selectedCompany, value))
                {
                    (CreateClientCommand as RelaisCommande)?.RaiseCanExecuteChanged();
                    SearchClient();
                }
            }
        }

        #endregion

        private string _clientSearchText;

        public string ClientSearchText
        {
            get => _clientSearchText;
            set
            {
                if (SetProperty(ref _clientSearchText, value))
                {
                    SearchClient();
                }
            }
        }


        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand CreateTicketCommand { get; }
        public ICommand CreateClientCommand { get; }

        #endregion

        #endregion

        public CreateTicketVM(
            UserSession session,
            INavigationService navigation,
            IDisctrictService districtService,
            ITicketUrgencyService ticketUrgencyService,
            ITicketService ticketService,
            IClientService clientService,
            ICompanyService companyService,
            ITranslateService translateService
            ) : base(navigation, translateService)
        {
            _districtService = districtService;
            _ticketUrgencyService = ticketUrgencyService;
            _ticketService = ticketService;
            _clientService = clientService;
            _companyService = companyService;
            _session = session;

            DistrictsList = _districtService.GetAllDistricts();
            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            CompaniesList = _companyService.GetAllCompanies();

            CreateTicketCommand = new RelaisCommande(CreateTicket, CanCreateTicket);
            CreateClientCommand = new RelaisCommande(CreateClient, CanCreateClient);

            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(_session.HomePage);
            });
        }

        #region Command Methods

        private bool CanCreateTicket()
        {
            return
                !IsCreatingTicket &&
                !string.IsNullOrWhiteSpace(TicketTitle) &&
                !string.IsNullOrWhiteSpace(TicketDescription) &&
                SelectedDistrict != null &&
                SelectedUrgency != null &&
                SelectedClient != null;
        }
        private async void CreateTicket()//creer le ticket et mettre en DB
        {
            if(!PermissionCanCreateTicket)
            {
                MessageBox.Show("You don't have permission to create a ticket.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            IsCreatingTicket = true;
            try
            {
                Ticket newTicket = new Ticket
                {
                    Title = TicketTitle,
                    Description = TicketDescription,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    Level = 1,
                    IsEdited = false,
                    TicketReferee = new TicketReferee
                    {
                        LevelOneUserId = _session.UserId,
                        ReferredAt = DateTime.UtcNow
                    },

                    ClientId = SelectedClient.Id,
                    TicketStatus = TicketStatus.OPEN,
                    TicketUrgencyId = SelectedUrgency.Id,
                    DistrictId = SelectedDistrict.Id,
                    CreatedBy = _session.CurrentUser,
                    AssignedToId = _session.UserId
                };

                int newTicketId = await _ticketService.CreateTicketAsync(newTicket);
                if (newTicketId > 0)
                {
                    MessageBox.Show("Ticket created.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    ResetForm();
                    _navigation.NavigateTo(Pages.TicketDetail, newTicketId);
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
                IsCreatingTicket = false;
            }
        }

        private async void SearchClient()
        {
            try
            {
                if (SelectedCompany == null)
                {
                    if (!string.IsNullOrWhiteSpace(ClientSearchText))
                        ClientsListResult = await _clientService.GetClientsByEmailAsync(ClientSearchText);
                    else
                        ClientsListResult = new List<Client>();//sinon la liste ne se vide pas quand on vide le textbox
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(ClientSearchText))
                        ClientsListResult = await _clientService.GetClientsByEmailFilteredByCompaniesAsync(SelectedCompany, ClientSearchText);
                    else
                        ClientsListResult = new List<Client>();//sinon la liste ne se vide pas quand on vide le textbox
                }


                Notifier();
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
        }

        private bool CanCreateClient()
        {
            return 
                NewClientName != null && 
                NewClientEmail != null &&
                SelectedCompany != null &&
                IsValidEmail(NewClientEmail);
        }
        private async void CreateClient()
        {
            Client newClient = new() {
                Name = NewClientName,
                Email = NewClientEmail,
                CompanyId = SelectedCompany.Id
            };
            await _clientService.CreateClientAsync(newClient);

            ClientSearchText = newClient.Email;
            ClientsListResult = new List<Client> { newClient };
            SelectedClient = newClient;
        }


        #endregion

        #region Private Methods

        private void Notifier()
        {
            OnPropertyChanged(nameof(TicketTitle));
            OnPropertyChanged(nameof(TicketDescription));
            OnPropertyChanged(nameof(SelectedDistrict));
            OnPropertyChanged(nameof(ClientsListResult));
        }

        private void ResetForm()
        {
            TicketTitle = string.Empty;
            TicketDescription = string.Empty;
            SelectedDistrict = null;
            SelectedUrgency = null;
            Notifier();
        }

        private bool IsValidEmail(string email)
        {
            bool isValid = false;
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    var mailAddress = new MailAddress(email);
                    return true;
                }
                catch (FormatException)
                {
                }
            }
            return isValid;
        }

        #endregion
    }
}
