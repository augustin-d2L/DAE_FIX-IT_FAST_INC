using LiveChartsCore.SkiaSharpView;
using MainApp.Helpers;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Threading;

namespace MainApp.ViewModels
{
    // écran 24/24 du call center, se refresh tout seul
    public class WallboardVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly AuthService _authService;
        private readonly IStatsService _statsService;
        private readonly DispatcherTimer _timer;

        #endregion

        #region Properties

        public string Clock { get; private set; } = string.Empty;
        public string TodayText { get; private set; } = string.Empty;
        public string LastUpdateText { get; private set; } = string.Empty;
        public bool HasConnectionError { get; private set; }

        public int ResolvedToday { get; private set; }
        public int ResolvedYesterday { get; private set; }
        public int CreatedToday { get; private set; }
        public int OpenNow { get; private set; }
        public int PoolN2 { get; private set; }
        public int PoolN3 { get; private set; }
        public int PoolTotal => PoolN2 + PoolN3;
        public int LateNow { get; private set; }

        public int ResolvedWeek { get; private set; }
        public string SolvedAtN1Week { get; private set; } = "—";
        public string AvgResolutionWeek { get; private set; } = "—";

        public int[] ResolvedPerDay { get; private set; } = [];
        public int[] CreatedPerDay { get; private set; } = [];
        public Axis[] WeekXAxes { get; private set; } = [];
        public Axis[] WeekYAxes { get; } = StatsHelper.ValueAxis(18);

        public IReadOnlyList<TechStatItem> TopTechs { get; private set; } = [];
        public bool IsTopEmpty => TopTechs.Count == 0;
        public IReadOnlyList<Ticket> LatestResolved { get; private set; } = [];

        #region Exit dialog

        private bool _isExitDialogOpen;
        public bool IsExitDialogOpen
        {
            get => _isExitDialogOpen;
            set => SetProperty(ref _isExitDialogOpen, value);
        }

        private string _exitPassword = string.Empty;
        public string ExitPassword
        {
            get => _exitPassword;
            set => SetProperty(ref _exitPassword, value ?? string.Empty);
        }

        private string _exitError = string.Empty;
        public string ExitError
        {
            get => _exitError;
            set
            {
                if (SetProperty(ref _exitError, value))
                    OnPropertyChanged(nameof(HasExitError));
            }
        }

        public bool HasExitError => !string.IsNullOrEmpty(ExitError);

        #endregion

        #endregion

        #region Commands

        public ICommand ShowExitCommand { get; }
        public ICommand CancelExitCommand { get; }
        public ICommand ConfirmExitCommand { get; }

        #endregion

        public WallboardVM(INavigationService navigation, UserSession session, AuthService authService, IStatsService statsService, ITranslateService translateService) : base(navigation, translateService)
        {
            _session = session;
            _authService = authService;
            _statsService = statsService;

            ShowExitCommand = new RelaisCommande(() =>
            {
                ExitError = string.Empty;
                IsExitDialogOpen = true;
            });
            CancelExitCommand = new RelaisCommande(() => IsExitDialogOpen = false);
            ConfirmExitCommand = new RelaisCommande(() => _ = ConfirmExitAsync());

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();

            Refresh();
        }

        #region Methods

        private void Refresh()
        {
            var culture = CultureInfo.GetCultureInfo(_translateService.CurrentLanguage);
            var now = DateTime.Now;
            Clock = now.ToString("HH:mm");
            TodayText = now.ToString("dddd d MMMM", culture);

            try
            {
                var tickets = _statsService.GetTickets();
                var today = DateTime.Today;
                var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); // lundi

                ResolvedToday = tickets.Count(t => t.ResolvedAt >= today);
                ResolvedYesterday = tickets.Count(t => t.ResolvedAt >= today.AddDays(-1) && t.ResolvedAt < today);
                CreatedToday = tickets.Count(t => t.CreatedAt >= today);
                OpenNow = tickets.Count(t => t.IsOpen());
                PoolN2 = tickets.Count(t => t.IsOpen() && t.AssignedToId == null && t.Level == 2);
                PoolN3 = tickets.Count(t => t.IsOpen() && t.AssignedToId == null && t.Level == 3);
                LateNow = tickets.Count(t => t.IsLate());

                var week = tickets.Where(t => t.ResolvedAt >= weekStart).ToList();
                ResolvedWeek = week.Count;
                SolvedAtN1Week = StatsHelper.Percent(week.Count(t => t.Level == 1), week.Count);
                AvgResolutionWeek = week.AvgResolution();

                var days = StatsHelper.Days(weekStart, weekStart.AddDays(6));
                ResolvedPerDay = days.Select(d => week.Count(t => t.ResolvedAt!.Value.Date == d)).ToArray();
                CreatedPerDay = days.Select(d => tickets.Count(t => t.CreatedAt.Date == d)).ToArray();
                WeekXAxes = StatsHelper.LabelAxis(days.Select(d => d.ToString("ddd", culture)).ToArray(), 18);

                // group par id, AsNoTracking donne une instance de User par ticket
                TopTechs = week.Where(t => t.AssignedTo != null)
                    .GroupBy(t => t.AssignedToId)
                    .Select(g => new { User = g.First().AssignedTo!, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(3)
                    .Select((x, i) => new TechStatItem(i + 1, x.User.Id, x.User.UserName ?? string.Empty, x.User.Role?.Level, 0, x.Count, string.Empty, string.Empty, 0))
                    .ToList();

                LatestResolved = tickets.Where(t => t.ResolvedAt != null)
                    .OrderByDescending(t => t.ResolvedAt)
                    .Take(5)
                    .ToList();

                HasConnectionError = false;
                LastUpdateText = string.Format(T("Str.Wall.LastUpdate"), now.ToString("HH:mm:ss"));
            }
            catch (Exception)
            {
                // db down: on garde les derniers chiffres, l'écran crash pas
                HasConnectionError = true;
            }

            OnPropertyChanged(string.Empty);
        }

        private async Task ConfirmExitAsync()
        {
            ExitError = string.Empty;

            // même mot de passe que le compte affichage
            var user = await _authService.LoginAsync(_session.UserName ?? string.Empty, ExitPassword);
            if (user == null)
            {
                ExitError = T("Str.Login.InvalidCredentials");
                return;
            }

            IsExitDialogOpen = false;
            _session.Logout();
            _navigation.NavigateTo(Pages.Login);
        }

        protected override void OnLanguageChanged() => Refresh();

        public override void Dispose()
        {
            _timer.Stop();
            base.Dispose();
        }

        #endregion
    }
}
