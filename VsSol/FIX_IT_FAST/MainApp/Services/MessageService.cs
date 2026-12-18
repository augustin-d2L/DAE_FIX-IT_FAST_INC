using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class MessageService(
        AppDbContext context,
        UserSession session) : IMessageService
    {
        public async Task<bool> SendMessageAsync(Message message)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "You must be logged in.");
            }

            context.Messages.Add(message);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
