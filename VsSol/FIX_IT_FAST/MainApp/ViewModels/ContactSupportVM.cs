using MainApp.Helpers.Commands;
using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.Design;
using System.Runtime.InteropServices.JavaScript;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels
{
    public partial class ContactSupportVM : BaseVM
    {
        private readonly IMessageSupportService _messageSupportService;
        private readonly UserSession _session;

        private string _subject = string.Empty;
        private string _message = string.Empty;

        public string Subject
        {
            get => _subject;
            set
            {
                if (SetProperty(ref _subject, value))
                {
                    _sendMessageCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                if (SetProperty(ref _message, value))
                {
                    _sendMessageCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private bool CanSendMessage => !string.IsNullOrWhiteSpace(Subject) && !string.IsNullOrWhiteSpace(Message);


        public ICommand AddDomainCommand { get; }
        public ICommand CancelCommand { get; }

        public ICommand SendMessageCommand => _sendMessageCommand;
        private readonly RelaisCommande _sendMessageCommand;

        public ContactSupportVM(INavigationService navigation, IMessageSupportService messageSupportService, UserSession session, ITranslateService translateService) : base(navigation, translateService)
        {
            _messageSupportService = messageSupportService;
            _session = session;

            
            CancelCommand = new RelaisCommande(GoBack);
            _sendMessageCommand = new RelaisCommande(SendMessage, () => CanSendMessage);
        }


        private async void SendMessage()
        {
            var subject = Subject.Trim();
            var message = Message.Trim();

            if (subject.Length == 0 || message.Length == 0)
            {
                return;
            }

            if (subject.Length > Validation.MaxSupportSubjectLength || message.Length > Validation.MaxSupportMessageLength)
            {
                return;
            }


            try
            {
                await _messageSupportService.SendMessage(subject, message, _session.UserId);
                MessageBox.Show(T("Str.ContactSupport.MessageSent"), T("Str.Common.Message"), MessageBoxButton.OK, MessageBoxImage.Information);

                GoBack();
            }
            catch (Exception)
            {
                MessageBox.Show(T("Str.ContactSupport.ErrorSendingMessage"), T("Str.Common.Error"), MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }
        private void GoBack()
        {
            _navigation.NavigateTo(_session.HomePage);
        }

        protected string T(string key) => _translateService.T(key);
    }
}