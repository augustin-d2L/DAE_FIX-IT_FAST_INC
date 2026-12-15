
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class TicketUrgencyVM : BaseVM
    {
        private readonly ITicketUrgencyService _urgencyService;

        public ObservableCollection<TicketUrgency> Urgencies { get; }
            = new();

        #region Properties

        private TicketUrgency? _selectedUrgency;

        public TicketUrgency? SelectedUrgency
        {
            get => _selectedUrgency;
            set
            {
                if (SetProperty(ref _selectedUrgency, value))
                {
                    Name = value?.Name ?? string.Empty;
                    Priority = value?.Priority.ToString() ?? "1";

                    OnPropertyChanged(nameof(IsEditing));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsEditing => SelectedUrgency != null;

        private string _name = string.Empty;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _priority = "1";

        public string Priority
        {
            get => _priority;
            set
            {
                if (SetProperty(ref _priority, value))
                {
                    OnPropertyChanged(nameof(IsPriorityValid));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsPriorityValid =>
            !string.IsNullOrWhiteSpace(Priority) &&
            int.TryParse(Priority, out int priority) &&
            priority > 0;

        private string _message = string.Empty;

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private bool _isBusy;

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand NewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand BackCommand { get; }

        #endregion

        public TicketUrgencyVM(
            INavigationService navigation,
            ITicketUrgencyService urgencyService,
            ITranslateService translateService)
            : base(navigation, translateService)
        {
            _urgencyService = urgencyService;

            NewCommand = new RelaisCommande(
                ClearForm,
                () => !IsBusy);

            SaveCommand = new RelaisCommandeParametre(
                _ => _ = SaveAsync(),
                _ => !IsBusy && IsPriorityValid);

            DeleteCommand = new RelaisCommandeParametre(
                _ => _ = DeleteAsync(),
                _ => !IsBusy && SelectedUrgency != null);

            BackCommand = new RelaisCommande(
                () => _navigation.NavigateTo(Pages.Employees),
                () => !IsBusy);

            LoadUrgencies();
        }

        #region Methods

        private void LoadUrgencies()
        {
            try
            {
                var urgencies =
                    _urgencyService.GetAllTicketUrgencies();

                Urgencies.Clear();

                foreach (var urgency in urgencies)
                {
                    Urgencies.Add(urgency);
                }
            }
            catch (Exception)
            {
                Message = "Unable to load urgencies.";
            }
        }

        private void ClearForm()
        {
            SelectedUrgency = null;
            Name = string.Empty;
            Priority = "1";
            Message = string.Empty;
        }

        private async Task SaveAsync()
        {
            if (IsBusy)
                return;

            if (!IsPriorityValid ||
                !int.TryParse(Priority, out int priority))
            {
                Message = "Please enter a valid positive priority.";
                return;
            }

            IsBusy = true;
            Message = string.Empty;

            try
            {
                if (SelectedUrgency == null)
                {
                    await _urgencyService.AddAsync(
                        Name, priority);

                    ClearForm();
                    LoadUrgencies();

                    Message = "Urgency added successfully.";
                }
                else
                {
                    await _urgencyService.UpdateAsync(
                        SelectedUrgency.Id,
                        Name,
                        priority);

                    ClearForm();
                    LoadUrgencies();

                    Message = "Urgency updated successfully.";
                }
            }
            catch (InvalidOperationException ex)
            {
                Message = ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                Message = ex.Message;
            }
            catch (Exception)
            {
                Message = "An error occurred while saving the urgency.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteAsync()
        {
            if (IsBusy || SelectedUrgency == null)
                return;

            var urgency = SelectedUrgency;

            var confirmation = MessageBox.Show(
                $"Are you sure you want to delete the urgency \"{urgency.Name}\"?",
                "Delete confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (confirmation != MessageBoxResult.Yes)
                return;

            IsBusy = true;
            Message = string.Empty;

            try
            {
                await _urgencyService.DeleteAsync(urgency.Id);

                ClearForm();
                LoadUrgencies();

                Message = "Urgency deleted successfully.";
            }
            catch (InvalidOperationException ex)
            {
                Message = ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                Message = ex.Message;
            }
            catch (Exception)
            {
                Message = "An error occurred while deleting the urgency.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion
    }
}
