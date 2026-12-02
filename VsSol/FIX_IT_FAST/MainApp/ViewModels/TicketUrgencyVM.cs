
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
                    Priority = value?.Priority ?? 1;

                    OnPropertyChanged(nameof(IsEditing));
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

        private int _priority = 1;

        public int Priority
        {
            get => _priority;
            set => SetProperty(ref _priority, value);
        }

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
                    CommandManager.InvalidateRequerySuggested();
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
            ITicketUrgencyService urgencyService, ITranslateService translateService)
            : base(navigation, translateService)
        {
            _urgencyService = urgencyService;

            NewCommand = new RelaisCommande(
                ClearForm,
                () => !IsBusy);

            SaveCommand = new RelaisCommandeParametre(
                _ => _ = SaveAsync(),
                _ => !IsBusy);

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
                Message = "Impossible de charger les criticités.";
            }
        }

        private void ClearForm()
        {
            SelectedUrgency = null;
            Name = string.Empty;
            Priority = 1;
            Message = string.Empty;
        }

        private async Task SaveAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            Message = string.Empty;

            try
            {
                if (SelectedUrgency == null)
                {
                    await _urgencyService.AddAsync(
                        Name, Priority);

                    ClearForm();
                    LoadUrgencies();

                    Message = "Criticité ajoutée avec succès.";
                }
                else
                {
                    await _urgencyService.UpdateAsync(
                        SelectedUrgency.Id,
                        Name,
                        Priority);

                    ClearForm();
                    LoadUrgencies();

                    Message = "Criticité modifiée avec succès.";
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
                Message = "Une erreur est survenue pendant l'enregistrement.";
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
                $"Voulez-vous vraiment supprimer la criticité « {urgency.Name} » ?",
                "Confirmation de suppression",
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

                Message = "Criticité supprimée avec succès.";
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
                Message = "Une erreur est survenue pendant la suppression.";
            }
            finally
            {
                IsBusy = false;
            }
        }


        #endregion
    }
}
