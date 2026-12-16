using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TicketSupportDetailVM : NavigableVM<int>
    {
        private MessageSupport? _message;
        public MessageSupport? Message
        {
            get => _message;
            private set
            {
                _message = value;
                OnPropertyChanged(nameof(Message)); 
            }
        }
        public ICommand GoBackCommand { get; }

        private readonly IMessageSupportService _messageSupportService;
        private readonly UserSession _session;
        public TicketSupportDetailVM(INavigationService navigation, UserSession session, ITranslateService translateService, IMessageSupportService messageSupportService)  : base(navigation, translateService)
        {
            _messageSupportService = messageSupportService;
            _session = session;
            GoBackCommand = new RelaisCommande(_ => _navigation.NavigateTo(Pages.TicketSupportList));
        }

        protected override async void OnNavigatedTo(int messageId)
        {
            try
            {
                var message = await _messageSupportService.GetMessage(messageId);
                if (message == null)
                {
                    MessageBox.Show(T("Str.Support.NotFound"), T("Str.Support.ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
                    GoToBack();
                    return;
                }

                Message = message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(T("Str.Support.LoadOneError"), T("Str.Support.ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
                GoToBack();
            }
        }

        private void GoToBack()
        {
            _navigation.NavigateTo(Pages.TicketSupportList);
        }

        protected string T(string key) => _translateService.T(key);
    }
}
