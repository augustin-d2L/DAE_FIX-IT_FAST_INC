using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System.Diagnostics;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public class AdminMessagesVM : BaseVM
    {
        private readonly UserSession _session;
        private readonly IMessageService _messageService;

        public IReadOnlyList<Message> MessageList { get; private set; } = new List<Message>();
        public bool HasNoMessages => MessageList.Count == 0;

        private Message? _selectedMessage;
        public Message? SelectedMessage
        {
            get => _selectedMessage;
            set
            {
                if (SetProperty(ref _selectedMessage, value) && value is { IsRead: false })
                {
                    _ = MarkAsReadAsync(value);
                }
            }
        }

        public ICommand GoToBackCommand { get; }

        public AdminMessagesVM(
            INavigationService navigation,
            ITranslateService translateService,
            UserSession session,
            IMessageService messageService
        ) : base(navigation, translateService)
        {
            _session = session;
            _messageService = messageService;

            GoToBackCommand = new RelaisCommande(() => _navigation.NavigateTo(_session.HomePage));
            LoadMessages();
        }

        private void LoadMessages()
        {
            MessageList = _messageService.GetAllMessages();
            OnPropertyChanged(nameof(MessageList));
            OnPropertyChanged(nameof(HasNoMessages));
        }

        private async Task MarkAsReadAsync(Message message)
        {
            message.IsRead = true;
            try
            {
                await _messageService.MarkMessageAsReadAsync(message.Id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                message.IsRead = false;
            }
        }
    }
}