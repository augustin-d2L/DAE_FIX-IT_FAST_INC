using MainApp.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.Interfaces
{
    internal interface IEmployeeService
    {
        public Task<List<Role>> GetAllRolesAsync();

        public IReadOnlyList<EmployeeListItem> GetAllEmployees();

        public Task<IdentityResult> ResetPasswordAsync(string userId, string newPassword);

        public Task<IdentityResult> CreateEmployeeAsync(string username, string email, string password, string selectedRoleId, string? phoneNumber = null, District? preferredDistrict = null);

        public IReadOnlyList<EmployeeListItem> GetTechniansByLevel(int level);

        public Task<User?> GetEmployeeByIdAsync(string userId);

        public Task<IdentityResult> UpdateEmployeeAsync(string userId, string username, string email, string selectedRoleId, string? phoneNumber = null, District? preferredDistrict = null);
    }
}
