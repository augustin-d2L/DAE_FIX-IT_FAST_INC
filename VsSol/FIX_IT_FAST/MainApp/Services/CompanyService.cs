using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class CompanyService(AppDbContext context) : ICompanyService
    {
        public IReadOnlyList<Company> GetAllCompanies() =>
            context.Company.ToList();
    }
}
