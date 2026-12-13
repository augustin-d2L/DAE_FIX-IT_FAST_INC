using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class CompanyService(AppDbContext context) : ICompanyService
    {
        public IReadOnlyList<Company> GetAllCompanies() =>
            context.Company.ToList();

        public IReadOnlyList<Company> GetAllCompaniesWithDomains() =>
            context.Company.AsNoTracking().Include(c => c.Domains).OrderBy(c => c.Name).ToList();

        public IReadOnlyList<CompanyDomain> GetAllDomains() =>
            context.CompanyDomains.AsNoTracking().Include(d => d.Company).OrderBy(d => d.Domain).ToList();

        public Company? GetCompanyById(int id) =>
            context.Company.AsNoTracking().Include(c => c.Domains).FirstOrDefault(c => c.Id == id);

        public int? FindCompanyIdByEmail(string email)
        {
            var at = email?.LastIndexOf('@') ?? -1;
            if (at < 0 || at == email!.Length - 1)
                return null;

            var domain = email[(at + 1)..].Trim().ToLower();

            return context.CompanyDomains.Where(d => d.Domain.ToLower() == domain)
                .Select(d => (int?)d.CompanyId).FirstOrDefault();
        }

        public bool NameExists(string name, int? excludeCompanyId = null)
        {
            var normalized = name.Trim().ToLower();
            return context.Company.Any(c => c.Name.ToLower() == normalized
                                         && (excludeCompanyId == null || c.Id != excludeCompanyId));
        }

        private void ValidateCompany(
            string name,
            string address,
            HashSet<string> domains,
            int? excludeCompanyId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Company name is required.");

            if (name.Length > Validation.MaxCompanyNameLength)
                throw new ArgumentException(
                    $"Company name must not exceed {Validation.MaxCompanyNameLength} characters.");

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Company address is required.");

            if (address.Length > Validation.MaxCompanyAddressLength)
                throw new ArgumentException(
                    $"Company address must not exceed {Validation.MaxCompanyAddressLength} characters.");

            if (NameExists(name, excludeCompanyId))
                throw new InvalidOperationException(
                    "A company with this name already exists.");

            if (domains.Count == 0)
                throw new ArgumentException(
                    "Add at least one email domain.");

            foreach (var domain in domains)
            {
                if (!Validation.DomainValide(domain))
                    throw new ArgumentException(
                        $"Invalid domain: {domain}.");

                var usedBy = GetCompanyNameUsingDomain(
                    domain, excludeCompanyId);

                if (usedBy != null)
                    throw new InvalidOperationException(
                        $"The domain {domain} is already used by {usedBy}.");
            }
        }

        // null si no domain input
        public string? GetCompanyNameUsingDomain(string domain, int? excludeCompanyId = null)
        {
            var normalized = domain.Trim().ToLower();
            return context.CompanyDomains
                .Where(d => d.Domain.ToLower() == normalized
                         && (excludeCompanyId == null || d.CompanyId != excludeCompanyId))
                .Select(d => d.Company.Name)
                .FirstOrDefault();
        }


        public async Task CreateCompanyAsync(
            string name,
            string address,
            IEnumerable<string> domains)
        {
            name = name?.Trim() ?? string.Empty;
            address = address?.Trim() ?? string.Empty;

            var normalizedDomains = NormalizeDomains(domains);

            ValidateCompany(
                name,
                address,
                normalizedDomains);

            var company = new Company
            {
                Name = name,
                Address = address,
                Domains = normalizedDomains
                    .Select(d => new CompanyDomain
                    {
                        Domain = d
                    })
                    .ToList()
            };

            context.Company.Add(company);

            await context.SaveChangesAsync();
        }



        public async Task UpdateCompanyAsync(
            int id,
            string name,
            string address,
            IEnumerable<string> domains)
        {
            var company = await context.Company
                .Include(c => c.Domains)
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new InvalidOperationException(
                    "Company not found.");

            name = name?.Trim() ?? string.Empty;
            address = address?.Trim() ?? string.Empty;

            var wanted = NormalizeDomains(domains);

            ValidateCompany(name, address, wanted, id);

            company.Name = name;
            company.Address = address;

            var current = company.Domains.ToList();

            foreach (var old in current.Where(
                d => !wanted.Contains(d.Domain)))
            {
                context.CompanyDomains.Remove(old);
            }

            var currentNames = current
                .Select(d => d.Domain)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var domain in wanted.Where(
                d => !currentNames.Contains(d)))
            {
                context.CompanyDomains.Add(new CompanyDomain
                {
                    Domain = domain,
                    CompanyId = company.Id
                });
            }

            await context.SaveChangesAsync();
        }



        private static HashSet<string> NormalizeDomains(
            IEnumerable<string> domains)
        {
            ArgumentNullException.ThrowIfNull(domains);

            var normalized = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var value in domains)
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Domain cannot be empty.");

                var domain = value.ToLowerInvariant();

                if (domain.StartsWith("@"))
                    domain = domain[1..];

                if (!Validation.DomainValide(domain))
                    throw new ArgumentException(
                        $"Invalid domain: {value}.");

                if (!normalized.Add(domain))
                    throw new ArgumentException(
                        $"Duplicate domain: {domain}.");
            }

            return normalized;
        }

    }
}
