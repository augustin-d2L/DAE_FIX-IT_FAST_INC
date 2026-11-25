using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public interface ICompanyService
    {
        public IReadOnlyList<Company> GetAllCompanies();

        public IReadOnlyList<Company> GetAllCompaniesWithDomains();

        public IReadOnlyList<CompanyDomain> GetAllDomains();

        public Company? GetCompanyById(int id);

        public int? FindCompanyIdByEmail(string email);

        public bool NameExists(string name, int? excludeCompanyId = null);

        public string? GetCompanyNameUsingDomain(string domain, int? excludeCompanyId = null);

        public Task CreateCompanyAsync(string name, string address, IEnumerable<string> domains);

        public Task UpdateCompanyAsync(int id, string name, string address, IEnumerable<string> domains);
    }
}
