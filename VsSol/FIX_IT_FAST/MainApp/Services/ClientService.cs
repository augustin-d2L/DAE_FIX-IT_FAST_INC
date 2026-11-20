using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class ClientService(AppDbContext context) : IClientService
    {
        public async Task<IReadOnlyList<Client>> GetClientsByEmailAsync(string email)
            => await Task.FromResult(context.Client.Where(c => c.Email.ToLower().Contains(email.ToLower())).ToList());

        public async Task<IReadOnlyList<Client>> GetClientsByEmailFilteredByCompaniesAsync(Company company, string email)
            => await Task.FromResult(context.Client.Where(c => c.Email.ToLower().Contains(email.ToLower()) && c.CompanyId == company.Id).ToList());

        public async Task CreateClientAsync(Client client)
        {
            context.Client.Add(client);
            await context.SaveChangesAsync();
        }
    }
}
