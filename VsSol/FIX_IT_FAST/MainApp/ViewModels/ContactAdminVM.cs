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
    public class ContactAdminVM : BaseVM
    {
        #region Fields

        private readonly UserSession _session;
        private readonly IMessageService _messageService;

        public event Action<Message>? MessageSent;
        public event Action? Closed;

        private bool _isOpen;

        public bool IsOpen
        {
            get => _isOpen;
            set => SetProperty(ref _isOpen, value);
        }

        private string _messageTitle = String.Empty;

        public string MessageTitle
        {
            get => _messageTitle; 
            set 
            {
                if(SetProperty(ref _messageTitle, value))
                {
                    (ContactAdminCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        private string _messageContent = String.Empty;

        public string MessageContent
        {
            get => _messageContent; 
            set 
            {
                if(SetProperty(ref _messageContent, value))
                {
                    (ContactAdminCommand as AsyncRelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand ContactAdminCommand { get; }
        public ICommand CancelCommand { get; }

        #endregion

        #region Constructor

        public ContactAdminVM(
            UserSession session, 
            INavigationService navigation, 
            ITranslateService translateService,
            IMessageService messageService
            ) : base(navigation, translateService)
        {
            _session = session;
            _messageService = messageService;

            ContactAdminCommand = new AsyncRelayCommand(ContactAdmin, CanContactAdmin);
            CancelCommand = new RelaisCommande(Close);
        }

        #endregion

        #region Contact Admin

        private bool CanContactAdmin()
            => Validation.EstObligatoire(MessageTitle)
                && Validation.LongueurValide(MessageTitle, 1, Validation.MaxMessageTitleLength)
                && Validation.EstObligatoire(MessageContent)
                && Validation.LongueurValide(MessageContent, 1, Validation.MaxMessageContentLength);
        private async Task ContactAdmin()
        {
            await RunSafeAsync(async () =>
            {
                var message = new Message(MessageTitle.Trim(), MessageContent.Trim(), _session.CurrentUser);
                await _messageService.SendMessageAsync(message);
                Close();
            }, "Erreur lors de l'envoi du message.");
        }

        #endregion

        #region Close

        private void Close()
        {
            MessageTitle = string.Empty;
            MessageContent = string.Empty;
            IsOpen = false;
            Closed?.Invoke();
        }

        #endregion
    }
}
