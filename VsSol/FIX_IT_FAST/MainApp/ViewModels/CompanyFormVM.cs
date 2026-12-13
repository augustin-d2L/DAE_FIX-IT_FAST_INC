using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class CompanyFormVM : BaseVM, INavigable
    {
        #region Fields

        private readonly ICompanyService _companyService;
        private readonly UserSession _session;

        // null = create, otherwise id of the edited company
        private int? _editedCompanyId;

        private bool _isBusy;

        #endregion

        #region Properties

        public bool IsEditMode => _editedCompanyId != null;

        private string _companyName = string.Empty;
        public string CompanyName
        {
            get => _companyName;
            set => SetProperty(ref _companyName, value);
        }

        private string _companyAddress = string.Empty;
        public string CompanyAddress
        {
            get => _companyAddress;
            set => SetProperty(ref _companyAddress, value);
        }

        public ObservableCollection<string> Domains { get; } = new();

        private string _newDomainText = string.Empty;
        public string NewDomainText
        {
            get => _newDomainText;
            set
            {
                if (SetProperty(ref _newDomainText, value))
                    (AddDomainCommand as RelaisCommande)?.RaiseCanExecuteChanged();
            }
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

        public ICommand AddDomainCommand { get; }
        public ICommand RemoveDomainCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        public CompanyFormVM(INavigationService navigation, ICompanyService companyService, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _companyService = companyService;
            _session = session;

            AddDomainCommand = new RelaisCommande(AddDomain, () => !string.IsNullOrWhiteSpace(NewDomainText));
            RemoveDomainCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is string domain)
                    Domains.Remove(domain);
            });
            SaveCommand = new RelaisCommande(() => _ = SaveAsync(), () => !_isBusy);
            CancelCommand = new RelaisCommande(() => _navigation.NavigateTo(Pages.ClientsAndCompanies));
        }

        #region Navigation / Load

        void INavigable.OnNavigatedTo(object? parameter)
        {
            _editedCompanyId = (parameter as Company)?.Id;
            OnPropertyChanged(nameof(IsEditMode));

            if (_editedCompanyId == null)
                return;

            var company = _companyService.GetCompanyById(_editedCompanyId.Value);
            if (company == null)
            {
                ErrorMessage = "Company not found.";
                return;
            }

            CompanyName = company.Name;
            CompanyAddress = company.Address;

            Domains.Clear();
            foreach (var domain in company.Domains.Select(d => d.Domain).OrderBy(d => d))
                Domains.Add(domain);
        }

        #endregion

        #region Domains

        private void AddDomain()
        {
            ErrorMessage = string.Empty;

            // accepts "@alpha.com" or "alpha.com"
            var domain = NewDomainText.ToLowerInvariant();

            if (domain.StartsWith("@"))
                domain = domain[1..];

            if (!Validation.DomainValide(domain))
            {
                ErrorMessage = "The domain is not valid (e.g. alpha.com).";
                return;
            }

            if (Domains.Any(d =>
                string.Equals(d, domain, StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = "This domain is already in the list.";
                return;
            }

            // one domain = one company (unique index in DB)
            var usedBy = _companyService.GetCompanyNameUsingDomain(domain, _editedCompanyId);
            if (usedBy != null)
            {
                ErrorMessage = $"This domain is already used by {usedBy}.";
                return;
            }

            Domains.Add(domain);
            NewDomainText = string.Empty;
        }

        #endregion

        #region Save

        private async Task SaveAsync()
        {
            if (_isBusy)
                return;

            ErrorMessage = string.Empty;

            if (!_session.HasPermission(Permission.MANAGE_COMPANY))
            {
                ErrorMessage = "You don't have permission to manage companies.";
                return;
            }

            var name = CompanyName.Trim();
            var address = CompanyAddress.Trim();

            if (!Validation.EstObligatoire(name) || !Validation.EstObligatoire(address))
            {
                ErrorMessage = "Name and address are required.";
                return;
            }

            if (_companyService.NameExists(name, _editedCompanyId))
            {
                ErrorMessage = "A company with this name already exists.";
                return;
            }

            // without a domain, no client can be matched to this company
            if (Domains.Count == 0)
            {
                ErrorMessage = "Add at least one email domain.";
                return;
            }

            try
            {
                _isBusy = true;

                if (IsEditMode)
                    await _companyService.UpdateCompanyAsync(_editedCompanyId!.Value, name, address, Domains);
                else
                    await _companyService.CreateCompanyAsync(name, address, Domains);

                MessageBox.Show(
                    IsEditMode ? "The company was updated." : "The company was created.",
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
