using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class ClientsAndCompaniesVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;

        private readonly IReadOnlyList<Client> _allClients;
        private readonly IReadOnlyList<Company> _allCompanies;

        #endregion

        #region Properties

        public ObservableCollection<Client> Clients { get; }
        public ObservableCollection<Company> Companies { get; }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilter();
            }
        }

        private bool CanCreateClient => _session.HasPermission(Permission.CREATE_CLIENT);
        private bool CanEditClient => _session.HasPermission(Permission.EDIT_CLIENT);
        private bool CanManageCompany => _session.HasPermission(Permission.MANAGE_COMPANY);

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand NewClientCommand { get; }
        public ICommand EditClientCommand { get; }
        public ICommand NewCompanyCommand { get; }
        public ICommand EditCompanyCommand { get; }

        #endregion

        public ClientsAndCompaniesVM(INavigationService navigation, IClientService clientService, ICompanyService companyService, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _session = session;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));

            NewClientCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.ClientForm),
                () => CanCreateClient);

            // same as employees: the row is sent to the form
            EditClientCommand = new RelaisCommandeParametre(
                parametre =>
                {
                    if (parametre is Client client)
                        _navigation.NavigateTo(Pages.ClientForm, client);
                },
                _ => CanEditClient);

            NewCompanyCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.CompanyForm),
                () => CanManageCompany);

            EditCompanyCommand = new RelaisCommandeParametre(
                parametre =>
                {
                    if (parametre is Company company)
                        _navigation.NavigateTo(Pages.CompanyForm, company);
                },
                _ => CanManageCompany);

            _allClients = clientService.GetAllClients();
            _allCompanies = companyService.GetAllCompaniesWithDomains();

            Clients = new ObservableCollection<Client>(_allClients);
            Companies = new ObservableCollection<Company>(_allCompanies);
        }

        #region Methods

        // search filters both tabs at once
        private void ApplyFilter()
        {
            var search = SearchText.Trim();

            var clients = string.IsNullOrEmpty(search)
                ? _allClients
                : _allClients.Where(c =>
                    (c.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Company?.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

            var companies = string.IsNullOrEmpty(search)
                ? _allCompanies
                : _allCompanies.Where(c =>
                    c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Address.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.DomainsText.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            Clients.Clear();
            foreach (var client in clients)
                Clients.Add(client);

            Companies.Clear();
            foreach (var company in companies)
                Companies.Add(company);
        }

        #endregion
    }
}
