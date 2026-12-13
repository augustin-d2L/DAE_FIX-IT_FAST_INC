using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using MainApp.Views;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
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
        private readonly ITicketImageService _ticketImageService;
        private bool PermissionCanCreateTicket => _session.HasPermission(Permission.CREATE_TICKET);
        private readonly IReadOnlyList<CompanyDomain> _allDomains;
        public IReadOnlyList<District> DistrictsList { get; }
        public IReadOnlyList<TicketUrgency> TicketUrgenciesList { get; }
        public IReadOnlyList<Company> CompaniesList { get; }
        private IReadOnlyList<Client> _clientsListResult = new List<Client>();
        public IReadOnlyList<Client> ClientsListResult
        {
            get => _clientsListResult;
            private set
            {
                if (SetProperty(ref _clientsListResult, value))
                    OnPropertyChanged(nameof(HasNoClientResults));
            }
        }
        
        public bool HasNoClientResults => !string.IsNullOrWhiteSpace(ClientSearchText) && ClientsListResult.Count == 0;
        private bool _forcingClientSearch = false;


        #region Functional Properties

        private bool _isCreatingTicket;

        public bool IsCreatingTicket
        {
            get => _isCreatingTicket;
            set
            {
                if (SetProperty(ref _isCreatingTicket, value))
                {
                    RefreshImageCommands();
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

                    if (value != null)
                    {
                        _forcingClientSearch = true;
                        try
                        {
                            ClientSearchText = value.Email;
                            ClientsListResult = new List<Client> { value };
                            SelectedCompany = CompaniesList.FirstOrDefault(c => c.Id == value.CompanyId);
                        }
                        finally
                        {
                            _forcingClientSearch = false;
                        }
                    }
                }
            }
        }

        #endregion

        #region Create Client Properties

        public ObservableCollection<CompanyDomain> DomainSuggestions { get; } = new();

        public bool HasDomainSuggestions => DomainSuggestions.Count > 0;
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


        private string _newClientEmail = string.Empty;

        public string NewClientEmail
        {
            get => _newClientEmail;
            set
            {
                if (SetProperty(ref _newClientEmail, value))
                {
                    DetectCompany();
                    UpdateDomainSuggestions();
                    ValidateEmailCompany();

                    (CreateClientCommand as RelaisCommande)?
                        .RaiseCanExecuteChanged();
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
                    ValidateEmailCompany();

                    (CreateClientCommand as RelaisCommande)?.RaiseCanExecuteChanged();

                    if (!_forcingClientSearch) SearchClient();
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
                if (SetProperty(ref _clientSearchText, value) && !_forcingClientSearch)
                {
                    SearchClient();
                }
            }
        }
        private string _emailErrorMessage = string.Empty;

        public string EmailErrorMessage
        {
            get => _emailErrorMessage;
            private set
            {
                if (SetProperty(ref _emailErrorMessage, value))
                {
                    OnPropertyChanged(nameof(HasEmailError));
                }
            }
        }

        public bool HasEmailError =>
            !string.IsNullOrWhiteSpace(EmailErrorMessage);
        private string _detectedCompanyName = "—";

        public string DetectedCompanyName
        {
            get => _detectedCompanyName;
            private set => SetProperty(ref _detectedCompanyName, value);
        }

        private bool _isNewClientOpen;
        public bool IsNewClientOpen
        {
            get => _isNewClientOpen;
            set => SetProperty(ref _isNewClientOpen, value);
        }

        #region Image Properties

        public ObservableCollection<TicketImage> SelectedImages { get; } = new();

        public int ImageCount => SelectedImages.Count;

        public int MaxImages => TicketImageService.MaxImagesPerTicket;

        private TicketImage? _selectedImage;

        public TicketImage? SelectedImage
        {
            get => _selectedImage;
            set
            {
                if (SetProperty(ref _selectedImage, value))
                {
                    RefreshImageCommands();
                }
            }
        }

        private bool _isLoadingImages;

        public bool IsLoadingImages
        {
            get => _isLoadingImages;
            private set
            {
                if (SetProperty(ref _isLoadingImages, value))
                {
                    RefreshImageCommands();
                }
            }
        }

        #endregion
        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand CreateTicketCommand { get; }
        public ICommand CreateClientCommand { get; }
        public ICommand AddImagesCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand OpenNewClientCommand { get; }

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
            ITicketImageService ticketImageService,
            ITranslateService translateService
            ) : base(navigation, translateService)
        {
            _districtService = districtService;
            _ticketUrgencyService = ticketUrgencyService;
            _ticketService = ticketService;
            _clientService = clientService;
            _companyService = companyService;
            _session = session;
            _ticketImageService = ticketImageService;

            DistrictsList = _districtService.GetAllDistricts();
            TicketUrgenciesList = _ticketUrgencyService.GetAllTicketUrgencies();
            CompaniesList = _companyService.GetAllCompanies();
            _allDomains = _companyService.GetAllDomains();
            CreateTicketCommand = new RelaisCommande(CreateTicket, CanCreateTicket);
            CreateClientCommand = new RelaisCommande(CreateClient, CanCreateClient);
            AddImagesCommand = new RelaisCommande(
            AddImages, CanAddImages);

            OpenNewClientCommand = new RelaisCommande(() =>
            {
                if (IsValidEmail(ClientSearchText))
                    NewClientEmail = ClientSearchText.Trim();
                IsNewClientOpen = true;
            });

            RemoveImageCommand = new RelaisCommande(
                RemoveImage, CanRemoveImage);

            SelectedImages.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(ImageCount));
                RefreshImageCommands();
            };
            GoToBackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(_session.HomePage);
            });
        }

        #region Command Methods

        
        private bool CanAddImages()
        {
            return PermissionCanCreateTicket &&
                   !IsCreatingTicket &&
                   !IsLoadingImages &&
                   SelectedImages.Count < MaxImages;
        }
        private async void AddImages()
        {
            if (!CanAddImages())
                return;

            var dialog = new OpenFileDialog
            {
                Title = "Select images",
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true,
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return;

            int remaining = MaxImages - SelectedImages.Count;

            if (dialog.FileNames.Length > remaining)
            {
                MessageBox.Show(
                    $"You can only add {remaining} more image(s).",
                    "Image limit",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            IsLoadingImages = true;

            try
            {
                foreach (string filePath in dialog.FileNames)
                {
                    try
                    {
                        var image = await _ticketImageService
                            .PrepareImageAsync(filePath);

                        SelectedImages.Add(image);
                        if (SelectedImage == null)
                        {
                            SelectedImage = image;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"{System.IO.Path.GetFileName(filePath)}: {ex.Message}",
                            "Image error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
            }
            finally
            {
                IsLoadingImages = false;
            }
        }
        private bool CanRemoveImage()
        {
            return PermissionCanCreateTicket &&
                   !IsCreatingTicket &&
                   !IsLoadingImages &&
                   SelectedImage != null;
        }
        private void RemoveImage()
        {
            if (!CanRemoveImage())
                return;

            SelectedImages.Remove(SelectedImage!);

            SelectedImage = null;
        }
        private void RefreshImageCommands()
        {
            (AddImagesCommand as RelaisCommande)?
                .RaiseCanExecuteChanged();

            (RemoveImageCommand as RelaisCommande)?
                .RaiseCanExecuteChanged();

            (CreateTicketCommand as RelaisCommande)?
                .RaiseCanExecuteChanged();
        }

        private bool CanCreateTicket()
        {
            return PermissionCanCreateTicket
                && !IsCreatingTicket
                && !IsLoadingImages
                && Validation.EstObligatoire(TicketTitle)
                && Validation.LongueurValide(
                    TicketTitle, 1, Validation.MaxTicketTitleLength)
                && Validation.EstObligatoire(TicketDescription)
                && Validation.LongueurValide(
                    TicketDescription, 1, Validation.MaxTicketDescriptionLength)
                && SelectedDistrict != null
                && SelectedUrgency != null
                && SelectedClient != null;
        }

        private async void CreateTicket()//creer le ticket et mettre en DB
        {
            if(!PermissionCanCreateTicket)
            {
                MessageBox.Show("You don't have permission to create a ticket.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!CanCreateTicket())
                return;
            IsCreatingTicket = true;
            try
            {
                Ticket newTicket = new Ticket
                {
                    Title = TicketTitle.Trim(),
                    Description = TicketDescription.Trim(),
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
                    AssignedToId = _session.UserId,

                    Images = SelectedImages.Select(image => new TicketImage
                    {
                        FileName = image.FileName,
                        ContentType = image.ContentType,
                        ImageData = image.ImageData.ToArray()
                    }).ToList()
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
            return _session.HasPermission(Permission.CREATE_CLIENT)
                && Validation.EstObligatoire(NewClientName)
                && Validation.LongueurValide(
                    NewClientName, 1, Validation.MaxClientNameLength)
                && Validation.EmailValide(NewClientEmail)
                && SelectedCompany != null
                && IsEmailCompanyValid();
        }

        private async void CreateClient()
        {
            if (!_session.HasPermission(Permission.CREATE_CLIENT))
            {
                MessageBox.Show("You don't have permission to create a client.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewClientName))
            {
                MessageBox.Show("Client name is required.");
                return;
            }
            if (!Validation.LongueurValide(
    NewClientName, 1, Validation.MaxClientNameLength))
            {
                MessageBox.Show(
                    $"Client name must not exceed {Validation.MaxClientNameLength} characters.");
                return;
            }

            if (!IsValidEmail(NewClientEmail))
            {
                MessageBox.Show("The email is not valid.");
                return;
            }

            if (SelectedCompany == null)
            {
                MessageBox.Show("Please choose a company.");
                return;
            }

            try
            {
                if (_companyService.FindCompanyIdByEmail(NewClientEmail)
                    != SelectedCompany.Id)
                {
                    MessageBox.Show("The email domain does not match the selected company.");
                    return;
                }

                if (_clientService.EmailExists(NewClientEmail))
                {
                    MessageBox.Show("This email is already used by another client.");
                    return;
                }

                Client newClient = new()
                {
                    Name = NewClientName.Trim(),
                    Email = NewClientEmail,
                    CompanyId = SelectedCompany.Id
                };

                await _clientService.CreateClientAsync(newClient);

                var created = (await _clientService.GetClientsByEmailAsync(newClient.Email)).FirstOrDefault();
                SelectedClient = created ?? newClient;

                SelectedClient = newClient;
                IsNewClientOpen = false;   
                NewClientName = string.Empty;
                NewClientEmail = string.Empty;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An error occurred while creating the client.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        #endregion

        #region Private Methods
        private void UpdateDomainSuggestions()
        {
            DomainSuggestions.Clear();

            var at = NewClientEmail.IndexOf('@');

            if (at >= 0 && NewClientEmail.IndexOf('@', at + 1) < 0)
            {
                var typed = NewClientEmail[(at + 1)..].Trim().ToLowerInvariant();

                var matches = _allDomains
                    .Where(d => d.Domain.StartsWith(typed, StringComparison.OrdinalIgnoreCase)
                             && !d.Domain.Equals(typed, StringComparison.OrdinalIgnoreCase))
                    .Take(6);

                foreach (var domain in matches)
                {
                    DomainSuggestions.Add(domain);
                }
            }

            OnPropertyChanged(nameof(HasDomainSuggestions));
        }
        private void Notifier()
        {
            OnPropertyChanged(nameof(TicketTitle));
            OnPropertyChanged(nameof(TicketDescription));
            OnPropertyChanged(nameof(SelectedDistrict));
            OnPropertyChanged(nameof(ClientsListResult));
        }
        public void ApplySuggestion(CompanyDomain domain)
        {
            var at = NewClientEmail.IndexOf('@');

            NewClientEmail = $"{NewClientEmail[..Math.Max(at, 0)]}@{domain.Domain}";

            ClearDomainSuggestions();
        }

        public void ClearDomainSuggestions()
        {
            if (DomainSuggestions.Count == 0)
                return;

            DomainSuggestions.Clear();

            OnPropertyChanged(nameof(HasDomainSuggestions));
        }
        private void DetectCompany()
        {
            int? companyId = FindCompanyIdByEmail(NewClientEmail);
            var company = CompaniesList.FirstOrDefault(c => c.Id == companyId);

            DetectedCompanyName = company?.Name ?? "—";

            if (company != null)
            {
                SelectedCompany = company;
            }
        }
        private bool IsEmailCompanyValid()
        {
            if (SelectedCompany == null || !IsValidEmail(NewClientEmail))
            {
                return false;
            }

            int? companyId = _companyService.FindCompanyIdByEmail(NewClientEmail);

            return companyId == SelectedCompany.Id;
        }
        private int? FindCompanyIdByEmail(string email)
        {
            int at = email.LastIndexOf('@');

            if (at < 0 || at == email.Length - 1)
                return null;

            string domain = email[(at + 1)..].Trim();

            foreach (var companyDomain in _allDomains)
            {
                if (companyDomain.Domain.Equals(
                    domain, StringComparison.OrdinalIgnoreCase))
                {
                    return companyDomain.CompanyId;
                }
            }

            return null;
        }
        private void ResetForm()
        {
            TicketTitle = string.Empty;
            TicketDescription = string.Empty;
            SelectedDistrict = null;
            SelectedUrgency = null;
            SelectedImages.Clear();
            SelectedImage = null;
            SelectedClient = null;
            ClientSearchText = string.Empty;
            Notifier();
        }
        private void ValidateEmailCompany()
        {
            EmailErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(NewClientEmail))
                return;

            if (!IsValidEmail(NewClientEmail))
            {
                EmailErrorMessage = "Invalid email address.";
                return;
            }

            int? companyId = _companyService.FindCompanyIdByEmail(NewClientEmail);

            if (companyId == null)
            {
                EmailErrorMessage = "Unknown company email domain.";
                return;
            }

            if (SelectedCompany == null || SelectedCompany.Id != companyId)
            {
                EmailErrorMessage = "The email does not match the selected company.";
            }
        }

        private bool IsValidEmail(string? email)
        {
            return Validation.EmailValide(email);
        }

        #endregion
    }
}
