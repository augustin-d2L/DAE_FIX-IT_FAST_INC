using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.Interfaces
{
    public interface IMessageSupportService
    {
        public Task<MessageSupport> SendMessage(string objectMessage, string message, string userId);

        

        public Task<IEnumerable<MessageSupport>> GetMessages();

        public Task<MessageSupport> GetMessage(int messageId);

        public int CountUnread();
    }
}
