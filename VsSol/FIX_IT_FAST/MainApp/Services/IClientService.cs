using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal interface IClientService
    {
        public Task<IReadOnlyList<Client>> GetClientsByEmailAsync(string email);

        public Task CreateClientAsync(Client client);
    }
}
