using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public interface IClientService
    {
        public Task<IReadOnlyList<Client>> GetClientsByEmailAsync(string email);

        public Task<IReadOnlyList<Client>> GetClientsByEmailFilteredByCompaniesAsync(Company company, string email);

        public Task CreateClientAsync(Client client);

        public IReadOnlyList<Client> GetAllClients();

        public Client? GetClientById(int id);

        public bool EmailExists(string email, int? excludeClientId = null);

        public Task UpdateClientAsync(int id, string name, string email, int companyId);
    }
}
