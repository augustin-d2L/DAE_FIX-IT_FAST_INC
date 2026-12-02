using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using MainApp.Helpers;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Globalization;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    // stats de gestion (admin ou VIEW_STATS)
    public class StatsVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly IStatsService _statsService;

        // 0 = tout
        private int _periodDays = 30;

        #endregion

        #region Properties
        // tout est refresh d'un coup dans Load() avec OnPropertyChanged(string.Empty)

        public int OpenCount { get; private set; }
        public int LateCount { get; private set; }
        public string SolvedAtN1 { get; private set; } = "—";
        public string AvgResolution { get; private set; } = "—";
        public string OnTimeRate { get; private set; } = "—";

        public int[] CreatedPerDay { get; private set; } = [];
        public int[] ResolvedPerDay { get; private set; } = [];
        public int[][] StatusValues { get; private set; } = [[0], [0], [0], [0]];
        public int StatusTotal { get; private set; }

        public int[] EscalatedByLevel { get; private set; } = [];
        public int[] SentBackByLevel { get; private set; } = [];
        public int[] AgeBuckets { get; private set; } = [];

        public WeightedPoint[] HeatPoints { get; private set; } = [];

        public int[] OpenByDistrict { get; private set; } = [];
        public int[] OnTimeByUrgency { get; private set; } = [];
        public int[] TicketsByCompany { get; private set; } = [];

        public IReadOnlyList<TechStatItem> Technicians { get; private set; } = [];
        public IReadOnlyList<AgedTicketItem> OldestTickets { get; private set; } = [];

        #region Axes (un axe par chart, LiveCharts aime pas les partager)

        public Axis[] DayXAxes { get; private set; } = [];
        public Axis[] FlowYAxes { get; } = StatsHelper.ValueAxis();
        public Axis[] LevelXAxes { get; private set; } = [];
        public Axis[] EscalationYAxes { get; } = StatsHelper.ValueAxis();
        public Axis[] AgeXAxes { get; private set; } = [];
        public Axis[] AgeYAxes { get; } = StatsHelper.ValueAxis();
        public Axis[] HourXAxes { get; } = StatsHelper.LabelAxis(Enumerable.Range(0, 24).Select(h => $"{h}h").ToArray());
        public Axis[] WeekdayYAxes { get; private set; } = [];
        public Axis[] DistrictXAxes { get; } = StatsHelper.HiddenAxis();
        public Axis[] DistrictYAxes { get; private set; } = [];
        public Axis[] UrgencyXAxes { get; private set; } = [];
        public Axis[] UrgencyYAxes { get; } = StatsHelper.ValueAxis();
        public Axis[] CompanyXAxes { get; } = StatsHelper.HiddenAxis();
        public Axis[] CompanyYAxes { get; private set; } = [];

        #endregion

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand SetPeriodCommand { get; }
        public ICommand OpenEmployeeCommand { get; }

        #endregion

        public StatsVM(INavigationService navigation, UserSession session, IStatsService statsService, ITranslateService translateService) : base(navigation, translateService)
        {
            _session = session;
            _statsService = statsService;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));

            SetPeriodCommand = new RelaisCommandeParametre(parametre =>
            {
                if (int.TryParse(parametre?.ToString(), out var days))
                {
                    _periodDays = days;
                    Load();
                }
            });

            OpenEmployeeCommand = new RelaisCommandeParametre(parametre =>
            {
                if (parametre is TechStatItem tech)
                    _navigation.NavigateTo(Pages.EmployeeStats, (tech.Id, Pages.Stats));
            });

            Load();
        }

        #region Methods

        private void Load()
        {
            var culture = CultureInfo.GetCultureInfo(_translateService.CurrentLanguage);
            var tickets = _statsService.GetTickets();

            var since = _periodDays > 0
                ? DateTime.Today.AddDays(1 - _periodDays)
                : tickets.Count > 0 ? tickets.Min(t => t.CreatedAt).Date : DateTime.Today;

            var open = tickets.Where(t => t.IsOpen()).ToList();
            var created = tickets.Where(t => t.CreatedAt >= since).ToList();
            var resolved = tickets.Where(t => t.ResolvedAt >= since).ToList();
            var levelChanges = _statsService.GetLevelChanges().Where(h => h.LocalDate() >= since).ToList();

            // right now
            OpenCount = open.Count;
            LateCount = open.Count(t => t.IsLate());
            SolvedAtN1 = StatsHelper.Percent(resolved.Count(t => t.Level == 1), resolved.Count);
            AvgResolution = resolved.AvgResolution();
            OnTimeRate = StatsHelper.Percent(resolved.Count(t => t.IsOnTime()), resolved.Count);

            // flow
            var days = StatsHelper.Days(since, DateTime.Today);
            CreatedPerDay = days.Select(d => created.Count(t => t.CreatedAt.Date == d)).ToArray();
            ResolvedPerDay = days.Select(d => resolved.Count(t => t.ResolvedAt!.Value.Date == d)).ToArray();
            DayXAxes = StatsHelper.LabelAxis(days.Select(d => d.ToString("d MMM", culture)).ToArray());

            StatusValues = Enum.GetValues<TicketStatus>().Select(s => new[] { created.Count(t => t.TicketStatus == s) }).ToArray();
            StatusTotal = created.Count;

            // escalations (vient de l'historique) + âge des ouverts
            var levels = Enumerable.Range(1, Math.Max(3, tickets.Count > 0 ? tickets.Max(t => t.Level) : 3)).ToArray();
            EscalatedByLevel = levels.Select(l => levelChanges.Count(h => h.LevelDelta() > 0 && h.OldValue == l.ToString())).ToArray();
            SentBackByLevel = levels.Select(l => levelChanges.Count(h => h.LevelDelta() < 0 && h.OldValue == l.ToString())).ToArray();
            LevelXAxes = StatsHelper.LabelAxis(levels.Select(l => $"N{l}").ToArray());

            var ages = open.Select(t => (DateTime.Now - t.CreatedAt).TotalDays).ToList();
            AgeBuckets = [ages.Count(a => a < 1), ages.Count(a => a >= 1 && a < 3), ages.Count(a => a >= 3 && a < 7), ages.Count(a => a >= 7)];
            AgeXAxes = StatsHelper.LabelAxis([T("Str.Stats.Age1"), T("Str.Stats.Age2"), T("Str.Stats.Age3"), T("Str.Stats.Age4")]);

            // heatmap: y 0 = dimanche en bas, lundi en haut
            HeatPoints = (from y in Enumerable.Range(0, 7)
                          from x in Enumerable.Range(0, 24)
                          select new WeightedPoint
                          {
                              X = x,
                              Y = y,
                              Weight = created.Count(t => MondayIndex(t.CreatedAt) == 6 - y && t.CreatedAt.Hour == x)
                          }).ToArray();
            WeekdayYAxes = StatsHelper.LabelAxis(Enumerable.Range(0, 7).Select(y => culture.DateTimeFormat.AbbreviatedDayNames[(7 - y) % 7]).ToArray());

            // breakdown (row chart: le plus gros en haut, donc tri croissant)
            var districts = open.GroupBy(t => t.District.Name).OrderBy(g => g.Count()).ToList();
            OpenByDistrict = districts.Select(g => g.Count()).ToArray();
            DistrictYAxes = StatsHelper.LabelAxis(districts.Select(g => g.Key).ToArray());

            var urgencies = resolved.GroupBy(t => t.TicketUrgency.Name).OrderByDescending(g => g.First().TicketUrgency.Priority).ToList();
            OnTimeByUrgency = urgencies.Select(g => g.Count(t => t.IsOnTime()) * 100 / g.Count()).ToArray();
            UrgencyXAxes = StatsHelper.LabelAxis(urgencies.Select(g => g.Key).ToArray());

            var companies = created.GroupBy(t => t.Client.Company.Name).OrderByDescending(g => g.Count()).Take(5).Reverse().ToList();
            TicketsByCompany = companies.Select(g => g.Count()).ToArray();
            CompanyYAxes = StatsHelper.LabelAxis(companies.Select(g => g.Key).ToArray());

            // techs
            Technicians = _statsService.GetTechnicians()
                .Select(u => new { User = u, Resolved = resolved.Where(t => t.AssignedToId == u.Id).ToList() })
                .OrderByDescending(x => x.Resolved.Count)
                .ThenBy(x => x.User.UserName)
                .Select((x, i) => new TechStatItem(
                    i + 1,
                    x.User.Id,
                    x.User.UserName ?? string.Empty,
                    x.User.Role?.Level,
                    open.Count(t => t.AssignedToId == x.User.Id),
                    x.Resolved.Count,
                    x.Resolved.AvgResolution(),
                    StatsHelper.Percent(x.Resolved.Count(t => t.IsOnTime()), x.Resolved.Count),
                    levelChanges.Count(h => h.UserId == x.User.Id && h.LevelDelta() > 0)))
                .ToList();

            OldestTickets = open.OrderBy(t => t.CreatedAt)
                .Take(5)
                .Select(t => new AgedTicketItem(t.Id, t.Title, $"{(DateTime.Now - t.CreatedAt).TotalDays:0} {T("Str.Stats.DayUnit")}", t.Level, t.IsLate()))
                .ToList();

            OnPropertyChanged(string.Empty);
        }

        // lundi = 0
        private static int MondayIndex(DateTime date) => ((int)date.DayOfWeek + 6) % 7;

        protected override void OnLanguageChanged() => Load();

        #endregion
    }
}
