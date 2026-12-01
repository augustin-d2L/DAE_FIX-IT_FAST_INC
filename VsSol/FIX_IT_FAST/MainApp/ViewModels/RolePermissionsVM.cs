
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class RolePermissionsVM : BaseVM
    {
        private readonly RoleService _roleService;

        public ObservableCollection<Role> Roles { get; } = new();

        public ObservableCollection<RolePermissionItem> Permissions { get; } = new();

        private Role? _selectedRole;
        public Role? SelectedRole
        {
            get => _selectedRole;
            set
            {
                if (SetProperty(ref _selectedRole, value))
                {
                    LoadSelectedPermissions();
                }
            }
        }

        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private bool _isSaving;
        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand BackCommand { get; }

        public RolePermissionsVM(
            INavigationService navigation,
            RoleService roleService, ITranslateService translateService) : base(navigation,translateService)
        {
            _roleService = roleService;

            SaveCommand = new RelaisCommandeParametre(
                _ => _ = SavePermissionsAsync(),
                _ => !IsSaving && SelectedRole != null);
            BackCommand = new RelaisCommande(() =>
            {
                _navigation.NavigateTo(Pages.Employees);
            });

            InitializePermissions();

            _ = LoadRolesAsync();
        }

        private void InitializePermissions()
        {
            foreach (Permission permission in Enum.GetValues<Permission>())
            {
                // NONE et ALL ne sont pas des permissions individuelles
                if (permission == Permission.NONE ||
                    permission == Permission.ALL)
                    continue;

                Permissions.Add(new RolePermissionItem
                {
                    Permission = permission,
                    DisplayName = permission.ToString()
                        .Replace("_", " ")
                });
            }
        }

        private async Task LoadRolesAsync()
        {
            try
            {
                var roles = await _roleService.GetRolesAsync();

                Roles.Clear();

                foreach (var role in roles)
                    Roles.Add(role);
            }
            catch (Exception)
            {
                Message = "Impossible de charger les rôles.";
            }
        }

        private void LoadSelectedPermissions()
        {
            Message = string.Empty;

            foreach (var item in Permissions)
            {
                item.IsSelected = SelectedRole != null &&
                    PermissionExtensions.HasPermission(
                        SelectedRole.Permissions,
                        item.Permission);
            }
        }

        private async Task SavePermissionsAsync()
        {
            if (SelectedRole == null || IsSaving)
                return;

            IsSaving = true;
            Message = string.Empty;

            try
            {
                var selectedPermissions = Permissions
                    .Where(p => p.IsSelected)
                    .Select(p => p.Permission)
                    .ToList();

                var combinedPermissions =
                    PermissionExtensions.CombinePermission(
                        selectedPermissions);

                var result =
                    await _roleService.UpdateRolePermissionsAsync(
                        SelectedRole.Id,
                        combinedPermissions);

                Message = result.Succeeded
                    ? "Permissions enregistrées avec succès."
                    : string.Join(
                        Environment.NewLine,
                        result.Errors.Select(e => e.Description));
            }
            catch (Exception)
            {
                Message = "Une erreur est survenue pendant l'enregistrement.";
            }
            finally
            {
                IsSaving = false;
            }
        }
    }
}
