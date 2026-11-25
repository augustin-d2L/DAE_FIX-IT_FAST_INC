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

        public async Task CreateCompanyAsync(string name, string address, IEnumerable<string> domains)
        {
            var company = new Company
            {
                Name = name,
                Address = address,
                Domains = NormalizeDomains(domains).Select(d => new CompanyDomain { Domain = d }).ToList()
            };

            context.Company.Add(company);
            await context.SaveChangesAsync();
        }

        public async Task UpdateCompanyAsync(int id, string name, string address, IEnumerable<string> domains)
        {
            var company = await context.Company
                .Include(c => c.Domains)
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new InvalidOperationException("Company not found.");

            company.Name = name;
            company.Address = address;

            var wanted = NormalizeDomains(domains);
            var current = company.Domains.ToList();

            foreach (var old in current.Where(d => !wanted.Contains(d.Domain.ToLower())))
                context.CompanyDomains.Remove(old);

            var currentNames = current.Select(d => d.Domain.ToLower()).ToHashSet();
            foreach (var domain in wanted.Where(d => !currentNames.Contains(d)))
                context.CompanyDomains.Add(new CompanyDomain { Domain = domain, CompanyId = company.Id });

            await context.SaveChangesAsync();
        }

        private static HashSet<string> NormalizeDomains(IEnumerable<string> domains) =>
            domains.Select(d => d.Trim().TrimStart('@').ToLower())
                   .Where(d => d.Length > 0)
                   .ToHashSet();
    }
}
