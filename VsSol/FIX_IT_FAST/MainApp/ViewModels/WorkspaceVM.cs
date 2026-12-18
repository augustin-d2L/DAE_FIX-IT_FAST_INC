using MainApp.Helpers;
using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace MainApp.ViewModels
{
    internal class WorkspaceVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly ITicketService _ticketService;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly DispatcherTimer? _timer;

        public bool CanCreateTicket => _session.HasPermission(Permission.CREATE_TICKET);

        public bool CanTakeTicket => _session.HasPermission(Permission.TAKE_TICKET);

        public bool CanAssignTicket => _session.HasPermission(Permission.ASSIGN_TICKET);

        public ContactAdminVM ContactAdminPopup { get; }

        public ObservableCollection<Ticket> MyTickets { get; } = new();
        public ObservableCollection<Ticket> PoolTickets { get; } = new();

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

        #region Commands

        public ICommand CreateTicketCommand { get; }
        public ICommand LogoutCommand { get; }

        public ICommand TakeTicketCommand { get; }

        public ICommand ContactAdminCommand { get; }

        #endregion

        #endregion

        public WorkspaceVM(INavigationService navigation, ITicketService ticketService, IServiceScopeFactory scopeFactory, UserSession session, ITranslateService translateService, IMessageService messageService) : base(navigation, translateService)
        {
            _session = session;
            _ticketService = ticketService;
            _scopeFactory = scopeFactory;

            CreateTicketCommand = new RelaisCommande(GoToCreateTicket, () => CanCreateTicket);
            LogoutCommand = new RelaisCommande(Logout);
            TakeTicketCommand = new RelaisCommande(t => TakeTicket(t as Ticket), t => t is Ticket && CanTakeTicket);

            ContactAdminPopup = new ContactAdminVM(session, navigation, translateService, messageService);
            ContactAdminPopup.MessageSent += message =>
            {
                MessageBox.Show("Message envoyé à l'administrateur.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            };

            ContactAdminCommand = new RelaisCommande(() => ContactAdminPopup.IsOpen = true);



            if (string.IsNullOrEmpty(_session.UserId))
            {
                _navigation.NavigateTo(Pages.Login);
                return;
            }


            MyTickets = new ObservableCollection<Ticket>(ticketService.GetUserTickets(_session.UserId));
            if (CanTakeTicket)
            {
                PoolTickets = GetPoolTickets(_ticketService);
            }

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();
        }

        private void GoToCreateTicket() => _navigation.NavigateTo(Pages.CreateTicket);

        // va chercher les tickets assignés/pool sans avoir à changer de page
        private void Refresh()
        {
            try
            {
                // diviser context pour deux threads simultanés (concurrency) (ex: take ticket)
                using var scope = _scopeFactory.CreateScope();
                var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();

                MyTickets.SyncWith(ticketService.GetUserTickets(_session.UserId!));
                if (CanTakeTicket)
                    PoolTickets.SyncWith(GetPoolTickets(ticketService));
            }
            catch (Exception ex)
            {
                // db down ou context occupé, on réessaie au prochain tick
                Debug.WriteLine(ex);
            }
        }



        private ObservableCollection<Ticket> GetPoolTickets(ITicketService ticketService)
        {

            if (string.IsNullOrEmpty(_session.UserId))
            {
                Logout();
                _navigation.NavigateTo(Pages.Login);
            }

            if (_session.UserLevel == null)
            {
                return new ObservableCollection<Ticket>(ticketService.GetAllTickets());
            }

            return new ObservableCollection<Ticket>(ticketService.GetPoolTickets(_session.UserLevel.Value, _session.UserDistrictIds));
        }

        private void Logout()
        {
            _session.Logout();
            _navigation.NavigateTo(Pages.Login);
        }

        private async void TakeTicket(Ticket ticket)
        {
            if (!CanTakeTicket || _session.UserId == null)
            {
                MessageBox.Show(T("Str.Workspace.MissingTakeTicketPermission"), T("Str.Common.Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var canAssign = await _ticketService.AssignTicket(ticket.Id, _session.UserId, false);

            if (!canAssign)
            {
                MessageBox.Show(T("Str.Workspace.TicketAlreadyAssigned"), T("Str.Common.Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            PoolTickets.Remove(ticket);
            MyTickets.Add(ticket);

            _navigation.NavigateTo(Pages.TicketDetail, ticket.Id);
        }

        public override void Dispose()
        {
            _timer?.Stop();
            base.Dispose();
        }
    }
}
