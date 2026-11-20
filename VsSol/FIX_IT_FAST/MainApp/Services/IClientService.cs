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
    }
}
