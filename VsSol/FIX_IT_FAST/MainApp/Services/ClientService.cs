using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;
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

        public IReadOnlyList<Client> GetAllClients() => context.Client.AsNoTracking().Include(c => c.Company).OrderBy(c => c.Name).ToList();

        public Client? GetClientById(int id) =>
            context.Client.AsNoTracking().FirstOrDefault(c => c.Id == id);

        public bool EmailExists(string email, int? excludeClientId = null)
        {
            var normalized = email.Trim().ToLower();
            return context.Client.Any(c => c.Email.ToLower() == normalized
                                        && (excludeClientId == null || c.Id != excludeClientId));
        }

        public async Task UpdateClientAsync(int id, string name, string email, int companyId)
        {
            Client client = await context.Client.FindAsync(id)
                ?? throw new InvalidOperationException("Client not found.");

            client.Name = name;
            client.Email = email;
            client.CompanyId = companyId;

            await context.SaveChangesAsync();
        }
    }
}
