using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public class DisctrictService(AppDbContext context) : IDisctrictService
    {
        public IReadOnlyList<District> GetAllDistricts() =>
             context.District.ToList();
    }
}
