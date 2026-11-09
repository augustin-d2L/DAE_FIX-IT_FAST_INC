using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal interface ICompanyService
    {
        public IReadOnlyList<Company> GetAllCompanies();
    }
}
