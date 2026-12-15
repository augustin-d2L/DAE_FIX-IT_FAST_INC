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

        private string _messageKey = string.Empty;
        private string _rawMessage = string.Empty;

        public string Message =>
            !string.IsNullOrEmpty(_messageKey)
                ? T(_messageKey)
                : _rawMessage;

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

        #region Localization

        private void SetMessage(string key)
        {
            _messageKey = key;
            _rawMessage = string.Empty;

            OnPropertyChanged(nameof(Message));
        }

        private void SetRawMessage(string message)
        {
            _messageKey = string.Empty;
            _rawMessage = message;

            OnPropertyChanged(nameof(Message));
        }

        private void ClearMessage()
        {
            _messageKey = string.Empty;
            _rawMessage = string.Empty;

            OnPropertyChanged(nameof(Message));
        }

        protected override void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(Message));
        }

        #endregion

        #region Methods

        private bool LoadUrgencies()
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

                return true;
            }
            catch (Exception)
            {
                SetMessage("Str.Urgency.LoadError");
                return false;
            }
        }

        private void ClearForm()
        {
            SelectedUrgency = null;
            Name = string.Empty;
            Priority = "1";

            ClearMessage();
        }

        private async Task SaveAsync()
        {
            if (IsBusy)
                return;

            if (!IsPriorityValid ||
                !int.TryParse(Priority, out int priority))
            {
                SetMessage("Str.Urgency.InvalidPriority");
                return;
            }

            IsBusy = true;
            ClearMessage();

            try
            {
                if (SelectedUrgency == null)
                {
                    await _urgencyService.AddAsync(
                        Name, priority);

                    ClearForm();

                    if (LoadUrgencies())
                    {
                        SetMessage("Str.Urgency.AddSuccess");
                    }
                }
                else
                {
                    await _urgencyService.UpdateAsync(
                        SelectedUrgency.Id,
                        Name,
                        priority);

                    ClearForm();

                    if (LoadUrgencies())
                    {
                        SetMessage("Str.Urgency.UpdateSuccess");
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                SetRawMessage(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                SetRawMessage(ex.Message);
            }
            catch (Exception)
            {
                SetMessage("Str.Urgency.SaveError");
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
                string.Format(
                    T("Str.Urgency.DeleteConfirmation"),
                    urgency.Name),
                T("Str.Common.DeleteConfirmation"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (confirmation != MessageBoxResult.Yes)
                return;

            IsBusy = true;
            ClearMessage();

            try
            {
                await _urgencyService.DeleteAsync(urgency.Id);

                ClearForm();

                if (LoadUrgencies())
                {
                    SetMessage("Str.Urgency.DeleteSuccess");
                }
            }
            catch (InvalidOperationException ex)
            {
                SetRawMessage(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                SetRawMessage(ex.Message);
            }
            catch (Exception)
            {
                SetMessage("Str.Urgency.DeleteError");
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion
    }
}