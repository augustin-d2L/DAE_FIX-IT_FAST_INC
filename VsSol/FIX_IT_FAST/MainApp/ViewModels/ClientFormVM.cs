using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class ClientFormVM : BaseVM, INavigable
    {
        #region Fields

        private readonly IClientService _clientService;
        private readonly ICompanyService _companyService;
        private readonly UserSession _session;

        // null = create, otherwise id of the edited client
        private int? _editedClientId;

        private bool _isBusy;

        // loaded once, filtered in memory on each key
        private readonly IReadOnlyList<CompanyDomain> _allDomains;

        // no suggestions while filling the form in edit mode
        private bool _suppressSuggestions;

        #endregion

        #region Properties

        public IReadOnlyList<Company> CompaniesList { get; }

        public bool IsEditMode => _editedClientId != null;

        private string _clientName = string.Empty;
        public string ClientName
        {
            get => _clientName;
            set => SetProperty(ref _clientName, value);
        }

        private string _clientEmail = string.Empty;
        public string ClientEmail
        {
            get => _clientEmail;
            set
            {
                if (SetProperty(ref _clientEmail, value))
                {
                    DetectCompany();
                    UpdateDomainSuggestions();
                }
            }
        }

        private Company? _selectedCompany;
        public Company? SelectedCompany
        {
            get => _selectedCompany;
            set => SetProperty(ref _selectedCompany, value);
        }

        public ObservableCollection<CompanyDomain> DomainSuggestions { get; } = new();

        public bool HasDomainSuggestions => DomainSuggestions.Count > 0;

        private string _detectedCompanyName = "—";
        public string DetectedCompanyName
        {
            get => _detectedCompanyName;
            private set => SetProperty(ref _detectedCompanyName, value);
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                    OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        #endregion

        #region Commands

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        public ClientFormVM(INavigationService navigation, IClientService clientService, ICompanyService companyService, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _clientService = clientService;
            _companyService = companyService;
            _session = session;

            CompaniesList = _companyService.GetAllCompanies();
            _allDomains = _companyService.GetAllDomains();

            SaveCommand = new RelaisCommande(() => _ = SaveAsync(), () => !_isBusy);
            CancelCommand = new RelaisCommande(() => _navigation.NavigateTo(Pages.ClientsAndCompanies));
        }

        #region Navigation / Load

        void INavigable.OnNavigatedTo(object? parameter)
        {
            _editedClientId = (parameter as Client)?.Id;
            OnPropertyChanged(nameof(IsEditMode));

            if (_editedClientId == null)
                return;

            var client = _clientService.GetClientById(_editedClientId.Value);
            if (client == null)
            {
                ErrorMessage = "Client not found.";
                return;
            }

            ClientName = client.Name;
            _suppressSuggestions = true;
            ClientEmail = client.Email;
            _suppressSuggestions = false;
            // after the email, otherwise detection overwrites the client's real company
            SelectedCompany = CompaniesList.FirstOrDefault(c => c.Id == client.CompanyId);
        }

        #endregion

        #region Methods

        private void DetectCompany()
        {
            int? companyId = _companyService.FindCompanyIdByEmail(ClientEmail);
            var company = CompaniesList.FirstOrDefault(c => c.Id == companyId);

            DetectedCompanyName = company?.Name ?? "—";

            if (company != null)
                SelectedCompany = company;
        }

        // update domain proposition with each new input after @ entered
        private void UpdateDomainSuggestions()
        {
            DomainSuggestions.Clear();

            var at = ClientEmail.IndexOf('@');
            if (!_suppressSuggestions && at >= 0 && ClientEmail.IndexOf('@', at + 1) < 0)
            {
                var typed = ClientEmail[(at + 1)..].Trim().ToLowerInvariant();

                var matches = _allDomains
                    .Where(d => d.Domain.StartsWith(typed, StringComparison.OrdinalIgnoreCase)
                             && !d.Domain.Equals(typed, StringComparison.OrdinalIgnoreCase)) // already complete = nothing to suggest
                    .Take(6);

                foreach (var d in matches)
                    DomainSuggestions.Add(d);
            }

            OnPropertyChanged(nameof(HasDomainSuggestions));
        }

        // keeps what's before the @ and completes the domain
        public void ApplySuggestion(CompanyDomain domain)
        {
            var at = ClientEmail.IndexOf('@');
            ClientEmail = $"{ClientEmail[..Math.Max(at, 0)]}@{domain.Domain}"; // company detection follows on its own
            ClearDomainSuggestions();
        }

        public void ClearDomainSuggestions()
        {
            if (DomainSuggestions.Count == 0)
                return;

            DomainSuggestions.Clear();
            OnPropertyChanged(nameof(HasDomainSuggestions));
        }

        private async Task SaveAsync()
        {
            if (_isBusy)
                return;

            ErrorMessage = string.Empty;

            var permission = IsEditMode ? Permission.EDIT_CLIENT : Permission.CREATE_CLIENT;
            if (!_session.HasPermission(permission))
            {
                ErrorMessage = "You don't have permission to do this.";
                return;
            }

            var name = ClientName.Trim();
            var email = ClientEmail.Trim();

            if (!Validation.EstObligatoire(name))
            {
                ErrorMessage = "Client name is required.";
                return;
            }

            if (!Validation.EmailValide(email))
            {
                ErrorMessage = "The email is not valid.";
                return;
            }

            if (SelectedCompany == null)
            {
                ErrorMessage = "Please choose a company.";
                return;
            }

            if (_clientService.EmailExists(email, _editedClientId))
            {
                ErrorMessage = "This email is already used by another client.";
                return;
            }

            try
            {
                _isBusy = true;

                if (IsEditMode)
                {
                    await _clientService.UpdateClientAsync(_editedClientId!.Value, name, email, SelectedCompany.Id);
                }
                else
                {
                    await _clientService.CreateClientAsync(new Client
                    {
                        Name = name,
                        Email = email,
                        CompanyId = SelectedCompany.Id
                    });
                }

                MessageBox.Show(
                    IsEditMode ? "The client was updated." : "The client was created.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _navigation.NavigateTo(Pages.ClientsAndCompanies);
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while saving: " + ex.Message;
            }
            finally
            {
                _isBusy = false;
            }
        }

        #endregion
    }
}
