using LiveChartsCore.SkiaSharpView;
using MainApp.Helpers;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Globalization;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    // fiche d'un employé : perf + ses tickets + son activité (historique de tickets, commentaires, créations)
    public class EmployeeStatsVM : NavigableVM<(string UserId, string BackPage)>
    {
        #region Fields

        private const int MaxActivity = 50;

        private readonly IStatsService _statsService;

        private string _userId = string.Empty;
        private string _backPage = Pages.Stats;

        // 0 = tout
        private int _periodDays = 30;

        #endregion

        #region Properties

        public string UserName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string RoleName { get; private set; } = string.Empty;
        public int? Level { get; private set; }
        public bool HasLevel => Level != null;
        public string DistrictsText { get; private set; } = string.Empty;

        public int InProgress { get; private set; }
        public int Resolved { get; private set; }
        public string AvgResolution { get; private set; } = "—";
        public string OnTimeRate { get; private set; } = "—";
        public int Escalated { get; private set; }
        public int SentBack { get; private set; }

        public int[] ResolvedPerDay { get; private set; } = [];
        public Axis[] DayXAxes { get; private set; } = [];
        public Axis[] DayYAxes { get; } = StatsHelper.ValueAxis();

        public IReadOnlyList<Ticket> CurrentTickets { get; private set; } = [];
        public IReadOnlyList<ActivityItem> Activity { get; private set; } = [];
        public bool IsActivityEmpty => Activity.Count == 0;

        #endregion

        #region Commands

        public ICommand GoToBackCommand { get; }
        public ICommand SetPeriodCommand { get; }
        public ICommand OpenTicketCommand { get; }

        #endregion

        public EmployeeStatsVM(INavigationService navigation, IStatsService statsService, ITranslateService translateService) : base(navigation, translateService)
        {
            _statsService = statsService;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_backPage));

            SetPeriodCommand = new RelaisCommandeParametre(parametre =>
            {
                if (int.TryParse(parametre?.ToString(), out var days))
                {
                    _periodDays = days;
                    Load();
                }
            });

            OpenTicketCommand = new RelaisCommandeParametre(parametre =>
            {
                switch (parametre)
                {
                    case Ticket ticket:
                        _navigation.NavigateTo(Pages.TicketDetail, ticket.Id);
                        break;
                    case ActivityItem item:
                        _navigation.NavigateTo(Pages.TicketDetail, item.TicketId);
                        break;
                }
            });
        }

        #region Methods

        protected override void OnNavigatedTo((string UserId, string BackPage) parameter)
        {
            _userId = parameter.UserId;
            _backPage = parameter.BackPage;
            Load();
        }

        private void Load()
        {
            var user = _statsService.GetUser(_userId);
            if (user == null)
                return;

            var culture = CultureInfo.GetCultureInfo(_translateService.CurrentLanguage);

            UserName = user.UserName ?? string.Empty;
            Email = user.Email ?? string.Empty;
            RoleName = user.Role?.Name ?? "—";
            Level = user.Role?.Level;
            DistrictsText = user.Districts.Any() ? string.Join(", ", user.Districts.Select(d => d.Name)) : "—";

            var tickets = _statsService.GetTickets();
            var mine = tickets.Where(t => t.AssignedToId == _userId).ToList();

            var since = _periodDays > 0
                ? DateTime.Today.AddDays(1 - _periodDays)
                : mine.Count > 0 ? mine.Min(t => t.CreatedAt).Date : DateTime.Today;

            var resolved = mine.Where(t => t.ResolvedAt >= since).ToList();
            var levelChanges = _statsService.GetLevelChanges()
                .Where(h => h.UserId == _userId && h.LocalDate() >= since)
                .ToList();

            CurrentTickets = mine.Where(t => t.IsOpen()).OrderBy(t => t.CreatedAt).ToList();
            InProgress = CurrentTickets.Count;
            Resolved = resolved.Count;
            AvgResolution = resolved.AvgResolution();
            OnTimeRate = StatsHelper.Percent(resolved.Count(t => t.IsOnTime()), resolved.Count);
            Escalated = levelChanges.Count(h => h.LevelDelta() > 0);
            SentBack = levelChanges.Count(h => h.LevelDelta() < 0);

            var days = StatsHelper.Days(since, DateTime.Today);
            ResolvedPerDay = days.Select(d => resolved.Count(t => t.ResolvedAt!.Value.Date == d)).ToArray();
            DayXAxes = StatsHelper.LabelAxis(days.Select(d => d.ToString("d MMM", culture)).ToArray());

            Activity = BuildActivity(tickets);

            OnPropertyChanged(string.Empty);
        }

        // merge historique + commentaires + tickets créés, plus récent en premier
        private List<ActivityItem> BuildActivity(IReadOnlyList<Ticket> tickets)
        {
            var names = _statsService.GetUserNames();

            var fromHistory = _statsService.GetUserHistory(_userId, MaxActivity)
                .Select(h => new ActivityItem(h.LocalDate(), h.TicketId, HistoryText(h, names)));

            var fromComments = _statsService.GetUserComments(_userId, MaxActivity)
                .Select(c => new ActivityItem(c.PostedAt, c.TicketId, string.Format(T("Str.EmpStats.Commented"), Shorten(c.Content))));

            var fromCreated = tickets.Where(t => t.CreatedById == _userId)
                .Select(t => new ActivityItem(t.CreatedAt, t.Id, T("Str.EmpStats.Created")));

            return fromHistory.Concat(fromComments).Concat(fromCreated)
                .OrderByDescending(a => a.Date)
                .Take(MaxActivity)
                .ToList();
        }

        private string HistoryText(TicketHistory history, IReadOnlyDictionary<string, string> names)
        {
            switch (history.FieldName)
            {
                case nameof(Ticket.Level):
                    return string.Format(T(history.LevelDelta() > 0 ? "Str.EmpStats.EscalatedTo" : "Str.EmpStats.SentBackTo"), history.NewValue);

                case nameof(Ticket.AssignedToId):
                    if (string.IsNullOrEmpty(history.NewValue))
                        return T("Str.EmpStats.ToPool");
                    if (history.NewValue == _userId)
                        return T("Str.EmpStats.Took");
                    return string.Format(T("Str.EmpStats.AssignedTo"), names.GetValueOrDefault(history.NewValue, "?"));

                case nameof(Ticket.TicketStatus):
                    var status = Enum.TryParse<TicketStatus>(history.NewValue, out var parsed) ? parsed.String() : history.NewValue;
                    return string.Format(T("Str.EmpStats.Status"), status);

                default:
                    var field = history.FieldName switch
                    {
                        nameof(Ticket.Title) => T("Str.Ticket.Title"),
                        nameof(Ticket.Description) => T("Str.Ticket.Description"),
                        nameof(Ticket.TicketUrgencyId) => T("Str.Ticket.Urgency"),
                        nameof(Ticket.DistrictId) => T("Str.Ticket.District"),
                        nameof(Ticket.ClientId) => T("Str.Ticket.Client"),
                        _ => history.FieldName
                    };
                    return string.Format(T("Str.EmpStats.Edited"), field);
            }
        }

        private static string Shorten(string text) =>
            text.Length <= 60 ? text : text[..60] + "…";

        protected override void OnLanguageChanged() => Load();

        #endregion
    }
}
