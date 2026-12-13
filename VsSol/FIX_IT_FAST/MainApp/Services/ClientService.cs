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
            ArgumentNullException.ThrowIfNull(client);

            var name = client.Name?.Trim() ?? string.Empty;

            ValidateClient(
                name,
                client.Email,
                client.CompanyId);

            client.Name = name;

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

        private void ValidateClient(
            string name,
            string email,
            int companyId,
            int? excludeClientId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Client name is required.");

            if (name.Length > Validation.MaxClientNameLength)
                throw new ArgumentException(
                    $"Client name must not exceed {Validation.MaxClientNameLength} characters.");

            if (!Validation.EmailValide(email))
                throw new ArgumentException("Invalid email address.");

            if (!context.Company.Any(c => c.Id == companyId))
                throw new ArgumentException("The selected company does not exist.");

            if (EmailExists(email, excludeClientId))
                throw new InvalidOperationException(
                    "This email is already used by another client.");
        }



        public async Task UpdateClientAsync(
            int id,
            string name,
            string email,
            int companyId)
        {
            Client client = await context.Client.FindAsync(id)
                ?? throw new InvalidOperationException("Client not found.");

            name = name?.Trim() ?? string.Empty;

            ValidateClient(
                name,
                email,
                companyId,
                id);

            client.Name = name;
            client.Email = email;
            client.CompanyId = companyId;

            await context.SaveChangesAsync();
        }

    }
}
