using MainApp.Constants;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;

namespace MainApp.ViewModels.components
{
    internal class NotificationBellVM : BaseVM
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly UserSession _session;
        private readonly DispatcherTimer _timer;
        private bool _isLoading;

        public ObservableCollection<Notification> Notifications { get; } = new();

        public bool HasNotifications => Notifications.Count > 0;
        public bool IsEmpty => Notifications.Count == 0;
        public string BadgeText => Notifications.Count.ToString();

        public ICommand MarkAllReadCommand { get; }

        public NotificationBellVM(INavigationService navigation, ITranslateService translateService, IServiceScopeFactory scopeFactory, UserSession session) : base(navigation, translateService)
        {
            _scopeFactory = scopeFactory;
            _session = session;

            MarkAllReadCommand = new AsyncRelayCommand(MarkAllReadAsync, () => HasNotifications);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(NotificationConfig.RefreshSeconds) };
            _timer.Tick += async (_, _) => await LoadAsync();
            _timer.Start();

            // direct quand la cloche apparait (login ou changement de page)
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var user = _session.CurrentUser;

            // tick qui arrive pendant que l'autre attend encore la db
            if (_isLoading || user == null || _session.IsWallboardOnly)
                return;

            _isLoading = true;
            try
            {
                // nouveau scope = nouveau context, pas de conflit avec celui de la page (concurrency)
                using var scope = _scopeFactory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<NotificationScanner>().ScanAsync(user);
                var notifications = await scope.ServiceProvider.GetRequiredService<INotificationService>().GetForUserAsync(user.Id);

                Notifications.Clear();
                foreach (var notification in notifications)
                    Notifications.Add(notification);

                OnPropertyChanged(nameof(HasNotifications));
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(BadgeText));
                (MarkAllReadCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                // db down, retry on re load asybc
                Debug.WriteLine(ex);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task MarkAllReadAsync()
        {
            if (_session.UserId == null)
                return;

            try
            {
                using var scope = _scopeFactory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<INotificationService>().DeleteAllAsync(_session.UserId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            await LoadAsync();
        }

        public override void Dispose()
        {
            _timer.Stop();
            base.Dispose();
        }
    }
}
