using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace MainApp.Data.Context
{
    // données de démo : ~3 mois d'activité du call center, générées par rapport à maintenant (DateTime.Now)
    // roule seulement si la BD n'a aucun utilisateur. Pour regénérer : Update-Database 0, Update-Database, relancer l'app
    // les textes et les données de base sont dans DemoSeeder.Data.cs
    public partial class DemoSeeder
    {
        #region Types

        private sealed class Scenario
        {
            public string Key { get; init; } = string.Empty;
            public int District { get; init; }
            public double Weight { get; init; }
            public double[] Urgency { get; init; } = [];
            public double P1 { get; init; }
            public double P3 { get; init; } = 0.15;
            public double HoldRate { get; init; }
            public string Hold { get; init; } = string.Empty;
            public string[] Titles { get; init; } = [];
            public string[] Descs { get; init; } = [];
            public string[] N1 { get; init; } = [];
            public string[] N1Fix { get; init; } = [];
            public string[] Esc1 { get; init; } = [];
            public string[] N2 { get; init; } = [];
            public string[] N2Fix { get; init; } = [];
            public string[] Esc2 { get; init; } = [];
            public string[] N3 { get; init; } = [];
            public string[] N3Fix { get; init; } = [];

            public string[] Texts(string kind) => kind switch
            {
                "n1" => N1,
                "n1fix" => N1Fix,
                "esc1" => Esc1,
                "n2" => N2,
                "n2fix" => N2Fix,
                "esc2" => Esc2,
                "n3" => N3,
                "n3fix" => N3Fix,
                _ => []
            };
        }

        private sealed record CompanySeed(int Id, string Name, string Address, string Code, double Weight, string[] Domains);

        private sealed record MessageSeed(string SenderId, string Title, string Content, double HoursAgo, bool IsRead);

        private sealed record ClientSeed(int Id, int CompanyId, string Name, string Email, double Weight)
        {
            public string FirstName => (Name.StartsWith("Me ") ? Name[3..] : Name).Split(' ')[0];
        }

        private sealed record EmployeeSeed(string Id, string UserName, string Email, string Password, string RoleId, int[] Districts, double Weight, double Speed, double Skill);

        private sealed record Script(string Scenario, string Client, int Urgency, string Creator, string[] Steps, double Margin);

        // un ticket pendant la simulation
        private sealed class Sim(Scenario scenario, ClientSeed client)
        {
            public Scenario Sc { get; } = scenario;
            public ClientSeed Client { get; } = client;
            public Ticket Ticket { get; } = new();
            public TicketReferee Referee { get; } = new();
            public List<Comment> Comments { get; } = [];
            public List<TicketHistory> History { get; } = [];
            public Dictionary<string, HashSet<int>> Used { get; } = new();
            public string Poste { get; set; } = string.Empty;
            public int N { get; set; }
            public bool AfterBack { get; set; }
        }

        #endregion

        #region Fields

        private const int HistoryDays = 90;
        private const int ActionType = 1;
        private const int NoteType = 2;

        // chef d'équipe par niveau (ids des comptes t1, t2, t3)
        private static readonly Dictionary<int, string> Leads = new() { [1] = "5", [2] = "6", [3] = "7" };

        private static readonly Dictionary<int, string> VagueTitles = new()
        {
            [1] = "Problème réseau",
            [2] = "Problème logiciel",
            [3] = "Problème matériel",
            [4] = "Problème sécurité",
            [5] = "Problème de compte"
        };

        // texte de remplacement quand une liste est vide
        private static readonly Dictionary<string, string> Fallback = new()
        {
            ["n1"] = "n2",
            ["esc1"] = "n2",
            ["esc2"] = "n3",
            ["n1fix"] = "backfix",
            ["n2fix"] = "backfix",
            ["n3fix"] = "back3fix"
        };

        private readonly AppDbContext _db;
        private readonly DateTime _now;
        private readonly DateTime _today;
        private readonly Random _rng = new(2026);
        private readonly List<Sim> _tickets = [];
        private readonly List<(Sim Main, Sim Other)> _links = [];
        private readonly Dictionary<int, HashSet<DateTime>> _holidays = new();

        #endregion

        public static void SeedIfEmpty(AppDbContext db)
        {
            if (!db.Users.Any())
                new DemoSeeder(db, DateTime.Now).Run();

            // à part : s'ajoute aussi à une BD déjà remplie
            SeedMessagesIfEmpty(db);
        }

        private static void SeedMessagesIfEmpty(AppDbContext db)
        {
            if (db.Messages.Any())
                return;

            var now = DateTime.Now;
            var userIds = db.Users.Select(u => u.Id).ToHashSet();

            db.Messages.AddRange(Messages
                .Where(m => userIds.Contains(m.SenderId))   // ignore un expéditeur absent de la BD
                .Select(m => new Message
                {
                    SenderId = m.SenderId,
                    Title = m.Title,
                    Content = m.Content,
                    CreatedAt = now.AddHours(-m.HoursAgo),
                    IsRead = m.IsRead
                }));

            db.SaveChanges();
        }

        private DemoSeeder(AppDbContext db, DateTime now)
        {
            _db = db;
            _now = now;
            _today = now.Date;
        }

        #region Run

        private void Run()
        {
            var start = _today.AddDays(-HistoryDays);
            (int Hour, double Weight)[] weekdayHours = [(7, 1), (8, 6), (9, 10), (10, 11), (11, 9), (12, 5), (13, 8), (14, 10), (15, 9), (16, 6), (17, 2), (18, 1)];
            (int Hour, double Weight)[] weekendHours = [(9, 3), (10, 4), (11, 4), (12, 3), (13, 2), (14, 1)];
            double[] dayFactor = [1.25, 1.05, 1.0, 1.0, 0.85]; // lundi -> vendredi
            var n1 = Techs(1).ToList();

            var workdays = Enumerable.Range(0, HistoryDays + 1).Select(i => start.AddDays(i)).Where(IsWorkday).SkipLast(1).ToList();
            var outageDays = Enumerable.Range(0, 7).Select(_ => Pick(workdays)).ToHashSet();

            for (var day = start; day <= _today; day = day.AddDays(1))
            {
                var workday = IsWorkday(day);
                var progress = (day - start).Days / (double)HistoryDays;
                var lambda = workday
                    ? 12.5 * dayFactor[MondayIndex(day)] * (0.92 + 0.16 * progress)
                    : day.DayOfWeek == DayOfWeek.Saturday ? 1.6 : 0.7;
                var hours = workday ? weekdayHours : weekendHours;
                var count = Poisson(lambda);

                for (var i = 0; i < count; i++)
                {
                    var hour = hours[PickWeighted(hours.Select(h => h.Weight).ToList())].Hour;
                    var created = day.AddHours(hour).AddMinutes(Int(0, 59)).AddSeconds(Int(0, 59));
                    if (created > _now)
                        continue;

                    // la fin de semaine, un N1 de garde à tour de rôle
                    var creator = workday
                        ? PickBy(n1.Where(e => Present(e.Id, day)).ToList(), e => e.Weight).Id
                        : ISOWeek.GetWeekOfYear(day) % 2 == 0 ? "8" : "14";

                    var scenario = PickBy(Scenarios, s => s.Weight);
                    var company = PickBy(Companies, c => c.Weight);
                    var client = PickBy(Clients.Where(c => c.CompanyId == company.Id).ToList(), c => c.Weight);
                    var urgency = 1 + PickWeighted(scenario.Urgency);

                    Life(NewTicket(created, creator, scenario, client, urgency));
                }

                if (outageDays.Contains(day))
                    Outage(day);
            }

            Scripted();
            RecurringLinks();
            Save();
        }

        private void Save()
        {
            // ids dans l'ordre chronologique, comme un vrai auto-increment
            var ordered = _tickets.OrderBy(s => s.Ticket.CreatedAt).ToList();
            for (var i = 0; i < ordered.Count; i++)
            {
                var s = ordered[i];
                s.Ticket.Id = i + 1;
                s.Referee.Id = i + 1;
                s.Referee.TicketId = i + 1;
                foreach (var comment in s.Comments)
                    comment.TicketId = i + 1;
                foreach (var history in s.History)
                    history.TicketId = i + 1;
            }

            var comments = ordered.SelectMany(s => s.Comments).OrderBy(c => c.PostedAt).ThenBy(c => c.TicketId).ToList();
            for (var i = 0; i < comments.Count; i++)
                comments[i].Id = i + 1;

            var histories = ordered.SelectMany(s => s.History).OrderBy(h => h.ChangedAt).ThenBy(h => h.TicketId).ToList();
            for (var i = 0; i < histories.Count; i++)
                histories[i].Id = i + 1;

            var links = new List<TicketRelated>();
            var seen = new HashSet<(int, int)>();
            foreach (var (main, other) in _links)
            {
                int a = main.Ticket.Id, b = other.Ticket.Id;
                if (a == b || !seen.Add((Math.Min(a, b), Math.Max(a, b))))
                    continue;
                links.Add(new TicketRelated { TicketId = a, TicketLinkId = b });
            }

            var hasher = new PasswordHasher<User>();
            var districts = _db.District.ToList();
            var users = new List<User>();
            foreach (var e in Employees)
            {
                var user = new User
                {
                    Id = e.Id,
                    UserName = e.UserName,
                    NormalizedUserName = e.UserName.ToUpperInvariant(),
                    Email = e.Email,
                    NormalizedEmail = e.Email.ToUpperInvariant(),
                    EmailConfirmed = true,
                    IsAdmin = e.RoleId == "1",
                    RoleId = e.RoleId
                };
                user.PasswordHash = hasher.HashPassword(user, e.Password);
                foreach (var id in e.Districts)
                    user.Districts.Add(districts.First(d => d.Id == id));
                users.Add(user);
            }

            var domainId = 0;
            var domains = new List<CompanyDomain>();
            foreach (var c in Companies)
                foreach (var domain in c.Domains)
                    domains.Add(new CompanyDomain { Id = ++domainId, Domain = domain, CompanyId = c.Id });

            _db.Users.AddRange(users);
            _db.Company.AddRange(Companies.Select(c => new Company { Id = c.Id, Name = c.Name, Address = c.Address }));
            _db.CompanyDomains.AddRange(domains);
            _db.Client.AddRange(Clients.Select(c => new Client { Id = c.Id, Name = c.Name, Email = c.Email, CompanyId = c.CompanyId }));
            _db.Tickets.AddRange(ordered.Select(s => s.Ticket));
            _db.TicketReferees.AddRange(ordered.Select(s => s.Referee));
            _db.Comments.AddRange(comments);
            _db.TicketHistories.AddRange(histories);
            _db.TicketRelateds.AddRange(links);
            _db.SaveChanges();
        }

        #endregion

        #region Ticket lifecycle

        private Sim NewTicket(DateTime created, string creatorId, Scenario scenario, ClientSeed client, int urgency)
        {
            var s = new Sim(scenario, client)
            {
                N = Int(2, 9),
                Poste = $"{CompanyOf(client.CompanyId).Code}-PC{Int(1, 24):00}"
            };

            var tk = s.Ticket;
            tk.Title = Pick(scenario.Titles);
            var description = Fill(s, Pick(scenario.Descs));
            tk.Description = description.Length > 500 ? description[..500] : description;
            tk.CreatedAt = created;
            tk.UpdatedAt = created;
            tk.Level = 1;
            tk.IsEdited = false;
            tk.ClientId = client.Id;
            tk.TicketStatus = TicketStatus.OPEN;
            tk.TicketUrgencyId = urgency;
            tk.DistrictId = scenario.District;
            tk.AssignedToId = creatorId;
            tk.CreatedById = creatorId;

            s.Referee.LevelOneUserId = creatorId;
            s.Referee.ReferredAt = created.ToUniversalTime();

            _tickets.Add(s);
            return s;
        }

        // N1 : appel, quelques actions, puis règle ou escalade au pool N2
        private void Life(Sim s, bool forceEscalate = false)
        {
            var sc = s.Sc;
            var tk = s.Ticket;
            var a = tk.AssignedToId!;
            var t = tk.CreatedAt;
            var ext = tk.TicketUrgencyId == 1;

            var n1Fix = !forceEscalate && (sc.Esc1.Length == 0 || Chance(Math.Clamp(sc.P1 + Emp(a).Skill, 0, 0.98)));

            // mauvais département choisi par le N1, le chef N2 le corrige dans le pool
            var misfiled = !n1Fix && Chance(0.08);
            if (misfiled)
                tk.DistrictId = Pick(new[] { 1, 2, 3, 4, 5 }.Where(d => d != sc.District).ToList());

            t = t.AddMinutes(Range(1, 4));
            if (Chance(0.45) && !SetStatus(s, a, TicketStatus.IN_PROGRESS, t))
                return;

            var steps = Math.Min(Chance(0.55) ? 2 : 1, Math.Max(1, sc.N1.Length));
            for (var i = 0; i < steps; i++)
            {
                t = t.AddMinutes(Range(3, 10));
                if (!AddComment(s, a, ActionType, Text(s, "n1"), false, t))
                    return;
            }

            // chef N1 : urgence revue, ou ticket passé à un collègue
            if (Chance(0.02))
            {
                t = t.AddMinutes(Range(2, 15));
                var urgencies = new[] { 1, 3, 2 }.Where(u => u != tk.TicketUrgencyId).ToList();
                if (!Edit(s, Leads[1], nameof(Ticket.TicketUrgencyId), Pick(urgencies).ToString(), t))
                    return;
            }
            if (Chance(0.02))
            {
                var others = Techs(1).Where(e => e.Id != a && Present(e.Id, t)).Select(e => e.Id).ToList();
                t = AddWork(t, Range(20, 90));
                var colleague = Pick(others);
                if (!Take(s, Leads[1], colleague, t))
                    return;
                a = colleague;
            }

            if (n1Fix)
            {
                if (Chance(0.12 + (tk.TicketUrgencyId == 4 ? 0.12 : 0)))
                {
                    t = t.AddMinutes(Range(1, 3));
                    if (!AddComment(s, a, NoteType, Text(s, "wait"), false, t))
                        return;
                    t = AddWork(t, Chance(0.25) ? LogNormal(1600, 0.6) : LogNormal(240, 0.8), ext);
                }

                t = t.AddMinutes(Range(2, 8) * Emp(a).Speed);
                if (!AddComment(s, a, ActionType, Text(s, "n1fix"), true, t))
                    return;
                t = t.AddMinutes(Range(1, 3));
                if (!Resolve(s, a, t))
                    return;
                Close(s, a, t);
                return;
            }

            t = t.AddMinutes(Range(2, 6));
            if (!AddComment(s, a, NoteType, Text(s, "esc1"), false, t))
                return;
            t = t.AddMinutes(1);
            if (!Escalate(s, a, t))
                return;
            Stage2(s, t, misfiled);
        }

        // N2 : attente dans le pool, pris (ou assigné par t2), règle / monte au N3 / renvoie au N1
        private void Stage2(Sim s, DateTime t, bool misfiled)
        {
            var tk = s.Ticket;
            var lead = Leads[2];
            var ext = tk.TicketUrgencyId == 1;

            if (misfiled)
            {
                t = AddWork(t, Range(5, 40), ext);
                if (!Edit(s, lead, nameof(Ticket.DistrictId), s.Sc.District.ToString(), t))
                    return;
            }
            else if (Chance(0.05))
            {
                t = AddWork(t, Range(5, 40), ext);
                var urgencies = new[] { 1, 3, 2, 4 }.Where(u => u != tk.TicketUrgencyId).ToList();
                if (!Edit(s, lead, nameof(Ticket.TicketUrgencyId), Pick(urgencies).ToString(), t))
                    return;
                ext = tk.TicketUrgencyId == 1;
            }

            var taken = AddWork(t, PoolWait(2, tk.TicketUrgencyId), ext);
            string actor, b;
            if (Chance(0.15))
            {
                b = PickTech(2, tk.DistrictId, taken, false);
                actor = lead;
            }
            else
            {
                // le pool N2 est filtré par département, sinon c'est le chef qui assigne
                b = PickTech(2, tk.DistrictId, taken, true);
                actor = Emp(b).Districts.Contains(tk.DistrictId) ? b : lead;
            }
            if (!Take(s, actor, b, taken))
                return;
            t = taken;

            var steps = Math.Min(Int(1, 3), Math.Max(1, s.Sc.N2.Length));
            for (var i = 0; i < steps; i++)
            {
                t = AddWork(t, Work(2, tk.TicketUrgencyId) * Emp(b).Speed, ext);
                if (!AddComment(s, b, ActionType, Text(s, "n2"), false, t))
                    return;
            }

            var held = Hold(s, b, t, 2);
            if (held == null)
                return;
            t = held.Value;

            var x = Next();
            var p3 = s.Sc.N3.Length > 0 || s.Sc.N3Fix.Length > 0 || s.Sc.Esc2.Length > 0 ? s.Sc.P3 : 0;

            if (x < 0.07)
            {
                t = AddWork(t, Range(2, 10), ext);
                if (!AddComment(s, b, NoteType, Text(s, "back"), false, t))
                    return;
                t = t.AddMinutes(1);
                if (!SendBack(s, b, t))
                    return;
                var a = tk.AssignedToId!;
                t = AddWork(t, Range(20, 240), ext);
                if (!AddComment(s, a, ActionType, Text(s, "backfix"), true, t))
                    return;
                t = t.AddMinutes(2);
                if (!Resolve(s, a, t))
                    return;
                Close(s, a, t);
                return;
            }

            if (x < 0.07 + p3)
            {
                t = AddWork(t, Range(5, 20), ext);
                if (!AddComment(s, b, NoteType, Text(s, "esc2"), false, t))
                    return;
                t = t.AddMinutes(1);
                if (!Escalate(s, b, t))
                    return;
                Stage3(s, t);
                return;
            }

            t = AddWork(t, Range(5, 30) * Emp(b).Speed, ext);
            if (!AddComment(s, b, ActionType, Text(s, "n2fix"), true, t))
                return;
            t = t.AddMinutes(2);
            if (!Resolve(s, b, t))
                return;
            Close(s, b, t);
        }

        // N3 : tout le pool visible, préférence pour son département. règle ou renvoie au N2
        private void Stage3(Sim s, DateTime t)
        {
            var tk = s.Ticket;
            var lead = Leads[3];
            var ext = tk.TicketUrgencyId == 1;

            var taken = AddWork(t, PoolWait(3, tk.TicketUrgencyId), ext);
            var c = PickTech(3, tk.DistrictId, taken, false);
            var actor = Chance(0.2) ? lead : c;
            if (!Take(s, actor, c, taken))
                return;
            t = taken;

            var steps = Math.Min(tk.TicketUrgencyId == 1 ? 2 : Int(2, 3), Math.Max(1, s.Sc.N3.Length));
            for (var i = 0; i < steps; i++)
            {
                t = AddWork(t, Work(3, tk.TicketUrgencyId) * Emp(c).Speed, ext);
                if (!AddComment(s, c, ActionType, Text(s, "n3"), false, t))
                    return;
            }

            var held = Hold(s, c, t, 3);
            if (held == null)
                return;
            t = held.Value;

            if (Chance(0.06))
            {
                t = AddWork(t, Range(2, 10), ext);
                if (!AddComment(s, c, NoteType, Text(s, "back3"), false, t))
                    return;
                t = t.AddMinutes(1);
                if (!SendBack(s, c, t))
                    return;
                var b = tk.AssignedToId!;
                t = AddWork(t, Range(20, 180), ext);
                if (!AddComment(s, b, ActionType, Text(s, "back3fix"), true, t))
                    return;
                t = t.AddMinutes(2);
                if (!Resolve(s, b, t))
                    return;
                Close(s, b, t);
                return;
            }

            t = AddWork(t, Range(10, 40) * Emp(c).Speed, ext);
            if (!AddComment(s, c, ActionType, Text(s, "n3fix"), true, t))
                return;
            t = t.AddMinutes(2);
            if (!Resolve(s, c, t))
                return;
            Close(s, c, t);
        }

        // attente d'une pièce ou du fournisseur. null = coupé par maintenant
        private DateTime? Hold(Sim s, string userId, DateTime t, int level)
        {
            string? text = null;
            if (s.Sc.Hold.Length > 0 && Chance(s.Sc.HoldRate))
                text = Fill(s, s.Sc.Hold);
            else if (Chance(level == 3 ? 0.12 : 0.04))
                text = Pick(Generic["vendor"]);

            if (text == null)
                return t;

            t = AddWork(t, Range(5, 30));
            if (!AddComment(s, userId, NoteType, text, false, t))
                return null;
            t = AddWork(t, Range(3, 12) * 540);
            if (!AddComment(s, userId, ActionType, Text(s, "hold_res"), false, t))
                return null;
            return t;
        }

        // confirmation du client, sinon le chef ferme après une semaine
        private void Close(Sim s, string userId, DateTime t)
        {
            if (Chance(0.9))
            {
                var confirmed = AddWork(t, LogNormal(500, 0.7));
                if (!AddComment(s, userId, NoteType, Text(s, "close"), false, confirmed))
                    return;
                SetStatus(s, userId, TicketStatus.CLOSED, confirmed.AddMinutes(1));
            }
            else
            {
                SetStatus(s, Leads[s.Ticket.Level], TicketStatus.CLOSED, AddWork(t, 5 * 540 + Range(0, 300)));
            }
        }

        // panne chez un client : plusieurs appels, un billet principal escaladé, les autres attendent après lui
        private void Outage(DateTime day)
        {
            var choices = new (string Key, int[] Companies)[]
            {
                ("net-panne", Array.Empty<int>()),
                ("net-vpn", Array.Empty<int>()),
                ("log-dossiers", new[] { 1, 10 }),
                ("sec-phishing", Array.Empty<int>()),
                ("log-pos", new[] { 2, 6, 13 }),
                ("log-metier", new[] { 7, 3, 14 })
            };
            var (key, companies) = Pick(choices);
            var companyId = companies.Length > 0
                ? Pick(companies)
                : Pick(Companies.Where(c => Clients.Count(x => x.CompanyId == c.Id) >= 3).Select(c => c.Id).ToList());

            var t0 = day.AddHours(Pick(new[] { 9, 10, 11, 13, 14 })).AddMinutes(Int(0, 50)).AddSeconds(Int(0, 59));
            if (t0 > _now)
                return;

            var scenario = Sc(key);
            var urgency = key is "net-panne" or "log-pos" or "log-dossiers" ? 1 : 3;
            var clients = Clients.Where(c => c.CompanyId == companyId).OrderBy(_ => Next()).ToList();
            var n1 = Techs(1).Where(e => Present(e.Id, day)).Select(e => e.Id).ToList();

            var main = NewTicket(t0, Pick(n1), scenario, clients[0], urgency);
            Life(main, forceEscalate: true);

            var t = t0;
            var count = Int(3, 4);
            foreach (var client in clients.Skip(1).Take(count - 1))
            {
                t = t.AddMinutes(Range(4, 15));
                if (t > _now)
                    break;
                var duplicate = NewTicket(t, Pick(n1), scenario, client, urgency);
                LifeDuplicate(duplicate, main);
                _links.Add((main, duplicate));
            }
        }

        private void LifeDuplicate(Sim s, Sim main)
        {
            var a = s.Ticket.AssignedToId!;
            var t = s.Ticket.CreatedAt.AddMinutes(Range(2, 5));
            if (!AddComment(s, a, NoteType, Text(s, "linked"), false, t))
                return;
            if (main.Ticket.ResolvedAt is not DateTime solved)
                return;

            t = (t > solved ? t : solved).AddMinutes(Range(5, 40));
            if (!AddComment(s, a, ActionType, Text(s, "linkedfix"), true, t))
                return;
            t = t.AddMinutes(1);
            if (!Resolve(s, a, t))
                return;
            Close(s, a, t);
        }

        // même client, même problème dans les 10 jours : souvent lié par le tech
        private void RecurringLinks()
        {
            var last = new Dictionary<(int, string), Sim>();
            var count = 0;
            foreach (var s in _tickets.OrderBy(x => x.Ticket.CreatedAt))
            {
                var key = (s.Client.Id, s.Sc.Key);
                if (last.TryGetValue(key, out var previous)
                    && (s.Ticket.CreatedAt - previous.Ticket.CreatedAt).TotalDays <= 10
                    && Chance(0.5)
                    && count < 25)
                {
                    _links.Add((previous, s));
                    count++;
                }
                last[key] = s;
            }
        }

        #endregion

        #region Scripted tickets

        private void Scripted()
        {
            foreach (var script in Scripts)
                RunScript(script);

            var main = RunScript(OutageScript);
            var t = main.Ticket.CreatedAt;
            foreach (var (client, creator) in new[] { ("Steve Larouche", "12"), ("Mathieu Côté", "14") })
            {
                t = t.AddMinutes(6);
                var duplicate = NewTicket(t, creator, main.Sc, ClientByName(client), 1);
                LifeDuplicate(duplicate, main);
                _links.Add((main, duplicate));
            }
        }

        // le billet est créé assez tôt pour que la dernière étape tombe "Margin" minutes de travail avant maintenant
        private Sim RunScript(Script script)
        {
            var total = script.Steps.Sum(step => double.Parse(step.Split('@')[1], CultureInfo.InvariantCulture)) + script.Margin;
            var created = SubWork(_now, total, true);
            var s = NewTicket(created, script.Creator, Sc(script.Scenario), ClientByName(script.Client), script.Urgency);
            var tk = s.Ticket;

            var realTitle = tk.Title;
            if (script.Steps.Any(step => step.StartsWith("title:")))
                tk.Title = VagueTitles[tk.DistrictId];

            var t = created;
            foreach (var step in script.Steps)
            {
                var parts = step.Split('@');
                t = AddWork(t, double.Parse(parts[1], CultureInfo.InvariantCulture), true);

                var op = parts[0].Split(':');
                var arg = op.Length > 1 ? op[1] : string.Empty;
                var who = tk.AssignedToId ?? string.Empty;
                var levelKind = $"n{tk.Level}";

                switch (op[0])
                {
                    case "prog":
                        SetStatus(s, who, TicketStatus.IN_PROGRESS, t);
                        break;
                    case "act":
                        AddComment(s, who, ActionType, Text(s, levelKind), false, t);
                        break;
                    case "wait":
                        AddComment(s, who, NoteType, Text(s, "wait"), false, t);
                        break;
                    case "hold":
                        AddComment(s, who, NoteType, s.Sc.Hold.Length > 0 ? Fill(s, s.Sc.Hold) : Text(s, "vendor"), false, t);
                        break;
                    case "up":
                        AddComment(s, who, NoteType, Text(s, tk.Level == 1 ? "esc1" : "esc2"), false, t);
                        Escalate(s, who, t.AddMinutes(1));
                        break;
                    case "take":
                        Take(s, arg, arg, t);
                        break;
                    case "assign":
                        var ids = arg.Split('>');
                        Take(s, ids[0], ids[1], t);
                        break;
                    case "back":
                    case "back3":
                        AddComment(s, who, NoteType, Text(s, op[0]), false, t);
                        SendBack(s, who, t.AddMinutes(1));
                        break;
                    case "fix":
                        var kind = s.AfterBack ? (tk.Level == 2 ? "back3fix" : "backfix") : levelKind + "fix";
                        AddComment(s, who, ActionType, Text(s, kind), true, t);
                        break;
                    case "resolve":
                        Resolve(s, who, t);
                        break;
                    case "urg":
                        var urgency = arg.Split('>');
                        Edit(s, urgency[0], nameof(Ticket.TicketUrgencyId), urgency[1], t);
                        break;
                    case "title":
                        Edit(s, arg, nameof(Ticket.Title), realTitle, t);
                        break;
                }
            }
            return s;
        }

        #endregion

        #region Events (mêmes effets que TicketService / TicketDetailVM)

        private bool Live(DateTime t) => t <= _now;

        private bool AddComment(Sim s, string userId, int type, string text, bool useful, DateTime t)
        {
            if (!Live(t))
                return false;

            s.Comments.Add(new Comment
            {
                Content = text.Length > 250 ? text[..250] : text,
                PostedAt = t,
                UserId = userId,
                CommentTypeId = type,
                IsUseful = useful
            });
            return true;
        }

        // l'historique est en UTC dans l'app
        private static void AddHistory(
    Sim s,
    string userId,
    string field,
    string? oldValue,
    string? newValue,
    DateTime t,
    Guid? actionId = null)
        {
            if (oldValue == newValue)
                return;

            s.History.Add(new TicketHistory
            {
                ActionId = actionId ?? Guid.NewGuid(),
                UserId = userId,
                ChangedAt = t.ToUniversalTime(),
                FieldName = field,
                OldValue = oldValue,
                NewValue = newValue
            });
        }

        private bool SetStatus(Sim s, string userId, TicketStatus status, DateTime t)
        {
            if (!Live(t))
                return false;

            if (s.Ticket.TicketStatus != status)
            {
                AddHistory(s, userId, nameof(Ticket.TicketStatus), s.Ticket.TicketStatus.ToString(), status.ToString(), t);
                s.Ticket.TicketStatus = status;
            }
            return true;
        }

        // TicketService.AssignTicket
        private bool Take(Sim s, string actorId, string userId, DateTime t)
        {
            if (!Live(t))
                return false;

            var tk = s.Ticket;
            var actionId = Guid.NewGuid();

            AddHistory(s, actorId, nameof(Ticket.AssignedToId),
                tk.AssignedToId, userId, t, actionId);

            tk.AssignedToId = userId;

            if (tk.TicketStatus != TicketStatus.IN_PROGRESS)
            {
                AddHistory(s, actorId, nameof(Ticket.TicketStatus),
                    tk.TicketStatus.ToString(),
                    TicketStatus.IN_PROGRESS.ToString(), t, actionId);

                tk.TicketStatus = TicketStatus.IN_PROGRESS;
            }

            switch (tk.Level)
            {
                case 1:
                    s.Referee.LevelOneUserId = userId;
                    break;
                case 2:
                    s.Referee.LevelTwoUserId = userId;
                    break;
                default:
                    s.Referee.LevelThreeUserId = userId;
                    break;
            }

            tk.UpdatedAt = t.ToUniversalTime();
            return true;
        }
        // TicketService.EscalateTicket(isUpper: true)
        private bool Escalate(Sim s, string actorId, DateTime t)
        {
            if (!Live(t))
                return false;

            var tk = s.Ticket;
            var actionId = Guid.NewGuid();

            AddHistory(s, actorId, nameof(Ticket.AssignedToId),
                tk.AssignedToId, null, t, actionId);

            AddHistory(s, actorId, nameof(Ticket.Level),
                tk.Level.ToString(),
                (tk.Level + 1).ToString(), t, actionId);

            tk.AssignedToId = null;
            tk.Level++;
            tk.UpdatedAt = t.ToUniversalTime();

            return true;
        }

        // TicketService.EscalateTicket(isUpper: false) : retourne à celui qui l'avait escaladé
        private bool SendBack(Sim s, string actorId, DateTime t)
        {
            if (!Live(t))
                return false;

            var tk = s.Ticket;
            var actionId = Guid.NewGuid();

            var backTo = tk.Level == 2
                ? s.Referee.LevelOneUserId
                : s.Referee.LevelTwoUserId;

            AddHistory(s, actorId, nameof(Ticket.AssignedToId),
                tk.AssignedToId, backTo, t, actionId);

            AddHistory(s, actorId, nameof(Ticket.Level),
                tk.Level.ToString(),
                (tk.Level - 1).ToString(), t, actionId);

            tk.AssignedToId = backTo;
            tk.Level--;
            tk.UpdatedAt = t.ToUniversalTime();
            s.AfterBack = true;

            return true;
        }

        // TicketDetailVM.ResolveTicket (il faut une action pertinente avant)
        private bool Resolve(Sim s, string userId, DateTime t)
        {
            if (!SetStatus(s, userId, TicketStatus.RESOLVED, t))
                return false;
            s.Ticket.ResolvedAt = t;
            return true;
        }

        // modif d'un chef dans TicketDetail (SaveTicketAsync)
        private bool Edit(Sim s, string leadId, string field, string newValue, DateTime t)
        {
            if (!Live(t))
                return false;

            var tk = s.Ticket;
            switch (field)
            {
                case nameof(Ticket.TicketUrgencyId):
                    AddHistory(s, leadId, field, tk.TicketUrgencyId.ToString(), newValue, t);
                    tk.TicketUrgencyId = int.Parse(newValue);
                    break;
                case nameof(Ticket.DistrictId):
                    AddHistory(s, leadId, field, tk.DistrictId.ToString(), newValue, t);
                    tk.DistrictId = int.Parse(newValue);
                    break;
                case nameof(Ticket.Title):
                    AddHistory(s, leadId, field, tk.Title, newValue, t);
                    tk.Title = newValue;
                    tk.IsEdited = true;
                    break;
            }
            return true;
        }

        #endregion

        #region Texts

        private static string Fill(Sim s, string text) =>
            text.Replace("{poste}", s.Poste).Replace("{prenom}", s.Client.FirstName).Replace("{n}", s.N.ToString());

        private static HashSet<int> UsedSet(Sim s, string kind)
        {
            if (!s.Used.TryGetValue(kind, out var used))
            {
                used = [];
                s.Used[kind] = used;
            }
            return used;
        }

        // étapes (n1/n2/n3) dans l'ordre, le reste au hasard. pas de répétition sur un même ticket
        private string Text(Sim s, string kind)
        {
            var pool = s.Sc.Texts(kind);
            var used = UsedSet(s, kind);
            var free = Enumerable.Range(0, pool.Length).Where(i => !used.Contains(i)).ToList();
            if (free.Count > 0)
            {
                var i = kind is "n1" or "n2" or "n3" ? free[0] : Pick(free);
                used.Add(i);
                return Fill(s, pool[i]);
            }

            var key = Generic.ContainsKey(kind) ? kind : Fallback.GetValueOrDefault(kind, kind);
            var generic = Generic.GetValueOrDefault(key) ?? Generic["n2"];
            var genericUsed = UsedSet(s, "g-" + key);
            var genericFree = Enumerable.Range(0, generic.Length).Where(i => !genericUsed.Contains(i)).ToList();
            if (genericFree.Count == 0)
                genericFree = Enumerable.Range(0, generic.Length).ToList();

            var j = Pick(genericFree);
            genericUsed.Add(j);
            return Fill(s, generic[j]);
        }

        #endregion

        #region Lookups

        private static int LevelOf(EmployeeSeed e) => e.RoleId switch
        {
            "2" => 1,
            "3" => 2,
            "4" => 3,
            _ => 0
        };

        private static EmployeeSeed Emp(string id) => Employees.First(e => e.Id == id);

        private static IEnumerable<EmployeeSeed> Techs(int level) => Employees.Where(e => LevelOf(e) == level);

        private static Scenario Sc(string key) => Scenarios.First(s => s.Key == key);

        private static ClientSeed ClientByName(string name) => Clients.First(c => c.Name == name);

        private static CompanySeed CompanyOf(int id) => Companies.First(c => c.Id == id);

        private bool Present(string userId, DateTime day)
        {
            if (!Absences.TryGetValue(userId, out var away))
                return true;
            var offset = (day.Date - _today).Days;
            return offset < away.From || offset > away.To;
        }

        // strict = seulement ceux du département s'il y en a
        private string PickTech(int level, int district, DateTime day, bool strict)
        {
            var techs = Techs(level).Where(e => Present(e.Id, day)).ToList();
            var match = techs.Where(e => e.Districts.Contains(district)).ToList();
            var pool = match.Count > 0 && (strict || Chance(0.75)) ? match : techs;
            return PickBy(pool, e => e.Weight).Id;
        }

        // minutes de travail
        private double PoolWait(int level, int urgency) => level == 2
            ? urgency switch { 1 => Range(5, 35), 3 => LogNormal(45, 0.6), 2 => LogNormal(150, 0.7), _ => LogNormal(700, 0.7) }
            : urgency switch { 1 => Range(5, 25), 3 => LogNormal(90, 0.6), 2 => LogNormal(300, 0.6), _ => LogNormal(1200, 0.6) };

        private double Work(int level, int urgency) => level == 2
            ? urgency switch { 1 => Range(10, 30), 3 => Range(20, 80), 2 => Range(30, 150), _ => Range(40, 240) }
            : urgency switch { 1 => Range(15, 45), 3 => Range(30, 120), _ => Range(60, 300) };

        #endregion

        #region Calendar

        // lundi = 0
        private static int MondayIndex(DateTime date) => ((int)date.DayOfWeek + 6) % 7;

        private bool IsWorkday(DateTime day)
        {
            if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                return false;
            if (!_holidays.TryGetValue(day.Year, out var holidays))
            {
                holidays = Holidays(day.Year);
                _holidays[day.Year] = holidays;
            }
            return !holidays.Contains(day.Date);
        }

        // fériés où le bureau est fermé (sans Pâques)
        private static HashSet<DateTime> Holidays(int year)
        {
            DateTime NthMonday(int month, int n)
            {
                var d = new DateTime(year, month, 1);
                while (d.DayOfWeek != DayOfWeek.Monday)
                    d = d.AddDays(1);
                return d.AddDays(7 * (n - 1));
            }

            var patriotes = new DateTime(year, 5, 24);
            while (patriotes.DayOfWeek != DayOfWeek.Monday)
                patriotes = patriotes.AddDays(-1);

            return [new DateTime(year, 1, 1), patriotes, new DateTime(year, 6, 24), new DateTime(year, 7, 1),
                    NthMonday(9, 1), NthMonday(10, 2), new DateTime(year, 12, 25), new DateTime(year, 12, 26)];
        }

        // heures de bureau 8h-17h, ou 7h-19h30 pour un urgent
        private static (DateTime Start, DateTime End) Window(DateTime day, bool ext) => ext
            ? (day.Date.AddHours(7), day.Date.AddHours(19.5))
            : (day.Date.AddHours(8), day.Date.AddHours(17));

        private DateTime AddWork(DateTime t, double minutes, bool ext = false)
        {
            while (minutes > 1e-9)
            {
                var (start, end) = Window(t, ext);
                if (!IsWorkday(t) || t >= end)
                {
                    var next = t.Date.AddDays(1);
                    while (!IsWorkday(next))
                        next = next.AddDays(1);
                    t = Window(next, ext).Start;
                    continue;
                }
                if (t < start)
                {
                    t = start;
                    continue;
                }
                var available = (end - t).TotalMinutes;
                if (minutes <= available)
                    return t.AddMinutes(minutes);
                minutes -= available;
                t = end;
            }
            return t;
        }

        private DateTime SubWork(DateTime t, double minutes, bool ext = false)
        {
            while (minutes > 1e-9)
            {
                var (start, end) = Window(t, ext);
                if (!IsWorkday(t) || t <= start)
                {
                    var previous = t.Date.AddDays(-1);
                    while (!IsWorkday(previous))
                        previous = previous.AddDays(-1);
                    t = Window(previous, ext).End;
                    continue;
                }
                if (t > end)
                {
                    t = end;
                    continue;
                }
                var available = (t - start).TotalMinutes;
                if (minutes <= available)
                    return t.AddMinutes(-minutes);
                minutes -= available;
                t = start;
            }
            return t;
        }

        #endregion

        #region Random

        private double Next() => _rng.NextDouble();

        private double Range(double min, double max) => min + (max - min) * _rng.NextDouble();

        private int Int(int min, int max) => _rng.Next(min, max + 1);

        private bool Chance(double p) => _rng.NextDouble() < p;

        private double LogNormal(double median, double sigma)
        {
            var u1 = 1.0 - _rng.NextDouble();
            var u2 = _rng.NextDouble();
            return median * Math.Exp(sigma * Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2));
        }

        private int Poisson(double lambda)
        {
            var limit = Math.Exp(-lambda);
            var k = 0;
            var p = 1.0;
            while (true)
            {
                p *= _rng.NextDouble();
                if (p <= limit)
                    return k;
                k++;
            }
        }

        private T Pick<T>(IReadOnlyList<T> items) => items[_rng.Next(items.Count)];

        private int PickWeighted(IReadOnlyList<double> weights)
        {
            var x = _rng.NextDouble() * weights.Sum();
            for (var i = 0; i < weights.Count; i++)
            {
                x -= weights[i];
                if (x < 0)
                    return i;
            }
            return weights.Count - 1;
        }

        private T PickBy<T>(IReadOnlyList<T> items, Func<T, double> weight) =>
            items[PickWeighted(items.Select(weight).ToList())];

        #endregion
    }
}
