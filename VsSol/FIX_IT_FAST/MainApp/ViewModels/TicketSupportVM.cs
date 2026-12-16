using MainApp.Helpers.Commands;
using MainApp.Models;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    internal class TicketSupportVM : BaseVM
    {
        private readonly IMessageSupportService _messageSupportService;
        private readonly UserSession _session;

        public ICommand GoBackCommand { get; }


        private MessageSupport? _selectedMessage;
        public MessageSupport? SelectedMessage
        {
            get => _selectedMessage;
            set
            {
                if (SetProperty(ref _selectedMessage, value) && value != null)
                {
                    _navigation.NavigateTo(Pages.TicketSupportDetail, value.Id);
                }
            }
        }

        public ObservableCollection<MessageSupport> Messages { get; } = new();


        public TicketSupportVM(INavigationService navigation, UserSession session, ITranslateService translateService, IMessageSupportService messageSupportService) : base(navigation, translateService)
        {
            _messageSupportService = messageSupportService;
            _session = session;
            _ = LoadMessages();
            GoBackCommand = new RelaisCommande(GoToBack);
        }

        private async Task LoadMessages()
        {
            try
            {
                var messages = await _messageSupportService.GetMessages();

                Messages.Clear();
                foreach (var message in messages)
                {
                    Messages.Add(message);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(T("Str.Support.LoadError"), T("Str.Support.ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void GoToBack()
        {
            _navigation.NavigateTo(_session.HomePage);
        }

        protected string T(string key) => _translateService.T(key);
    }
}
