using MainApp.Helpers;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Interop;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MainApp.ViewModels
{
    internal class TeamDashboardVM : BaseVM
    {
        #region Fields
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly UserSession _session;

        private Ticket? _selectedTicket;
        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                if (SetProperty(ref _selectedTicket, value) && value != null)
                {
                    _navigation.NavigateTo(Pages.TicketDetail, value.Id);
                }
            }
        }
        private string _currentFilter = "Tous";
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilter();
            }
        }

        public bool CanViewKnowledgeBase =>
    _session.HasPermission(Permission.VIEW_KNOWLEDGE_BASE);

        public ICommand GoToKnowledgeBaseCommand { get; }
        public string CurrentUserName => _session.CurrentUser?.UserName ?? string.Empty;

        public ObservableCollection<string> UserName;

        public bool CanAssignTicket => _session.HasPermission(Permission.ASSIGN_TICKET);

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand GoToStatsCommand { get; }
        public bool CanViewStats => _session.HasPermission(Permission.VIEW_STATS);

        #endregion

        private IReadOnlyList<Ticket> _allTickets = [];
        private readonly DispatcherTimer _timer;

        public ObservableCollection<Ticket> FilteredTickets { get; } = new();


        private int _countTotal;
        public int CountTotal
        {
            get => _countTotal;
            private set => SetProperty(ref _countTotal, value);
        }

        private int _countUnassigned;
        public int CountUnassigned
        {
            get => _countUnassigned;
            private set => SetProperty(ref _countUnassigned, value);
        }

        private int _countInProgress;
        public int CountInProgress
        {
            get => _countInProgress;
            private set => SetProperty(ref _countInProgress, value);
        }

        private int _countLate;
        public int CountLate
        {
            get => _countLate;
            private set => SetProperty(ref _countLate, value);
        }


        public ICommand FilterCommand { get; }
        public ICommand LogoutCommand { get; }

        #endregion

        public TeamDashboardVM(INavigationService navigation, IServiceScopeFactory scopeFactory, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _scopeFactory = scopeFactory;
            _session = session;
            GoToKnowledgeBaseCommand = new RelaisCommande(
    () => _navigation.NavigateTo(Pages.KnowledgeBase),
    () => CanViewKnowledgeBase);

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
            LogoutCommand = new RelaisCommande(Logout);
            GoToStatsCommand = new RelaisCommande(() => _navigation.NavigateTo(Pages.Stats));
            FilterCommand = new RelaisCommande(p => SetFilter(p as string));
            if (!CanAssignTicket)
            {
                MessageBox.Show("You don't have permission to access this page.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                _navigation.NavigateTo(_session.HomePage);
            }

            LoadData();

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            _timer.Tick += (_, _) => LoadData();
            _timer.Start();
        }


        private void LoadData()
        {
            try
            {
                // diviser context pour deux threads simultanés (concurrency)
                using var scope = _scopeFactory.CreateScope();
                _allTickets = scope.ServiceProvider.GetRequiredService<ITicketService>().GetLevelTickets(_session.UserLevel.Value);
            }
            catch (Exception ex)
            {
                // db down ou context occupé, on réessaie au prochain tick
                Debug.WriteLine(ex);
                return;
            }

            CountTotal = _allTickets.Count;
            CountUnassigned = _allTickets.Count(t => t.AssignedTo == null);
            CountInProgress = _allTickets.Count(t => t.TicketStatus.Equals(TicketStatus.IN_PROGRESS));
            CountLate = _allTickets.Count(IsLate);

            ApplyFilter();
        }

        private bool IsLate(Ticket ticket)
        {
            if (ticket.TicketStatus == TicketStatus.RESOLVED || ticket.TicketStatus == TicketStatus.CLOSED)
            {
                return false;
            }


            var delay = ticket.TicketUrgency?.DelayInHours;
            if (delay == null)
            {
                return false;
            }

            return DateTime.Now - ticket.CreatedAt > TimeSpan.FromHours(delay.Value);
        }
        

        private void SetFilter(string? filter)
        {
            _currentFilter = string.IsNullOrWhiteSpace(filter) ? "Tous" : filter;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Ticket> query = _allTickets;

            query = _currentFilter switch
            {
                "Unassigned" => query.Where(t => t.AssignedTo == null),
                "InProgress" => query.Where(t => t.TicketStatus == TicketStatus.IN_PROGRESS),
                "Late" => query.Where(IsLate),
                _ => query
            };

            var search = SearchText?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t =>
                    (t.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (t.Client?.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (t.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            FilteredTickets.SyncWith(query);
        }

        private void Logout()
        {
            _session.Logout();
            _navigation.NavigateTo(Pages.Login);
        }

        public override void Dispose()
        {
            _timer.Stop();
            base.Dispose();
        }
    }
}
