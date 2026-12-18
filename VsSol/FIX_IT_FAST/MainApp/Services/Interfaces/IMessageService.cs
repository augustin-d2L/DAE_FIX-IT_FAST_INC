using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.Interfaces
{
    public interface IMessageService
    {
        public Task<bool> SendMessageAsync(Message message);

        public IReadOnlyList<Message> GetAllMessages();

        public Task MarkMessageAsReadAsync(int messageId);
    }
}
