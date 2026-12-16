using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    public class MessageSupportService(AppDbContext context) : IMessageSupportService
    {
        public int CountUnread()
        {
            return context.MessageSupports.Count(m => !m.IsRead);
        }

        public Task<IEnumerable<MessageSupport>> GetMessages()
        {
            return null;
           // return await context.MessageSupports.Where(m => !m.IsRead).OrderByDescending(m => m.CreatedAt).ToListAsync();
        }

        public async Task MarkAsRead(int messageId)
        {
            try
            {
                var message = context.MessageSupports.FirstOrDefault(m => m.Id == messageId);
                if (message != null)
                {
                    message.IsRead = true;
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while marking the message as read.", ex);
            }
        }

        public async Task<MessageSupport> SendMessage(string objectMessage, string message, string userId)
        {
            try
            {
                var newMessage = new MessageSupport
                {
                    Object = objectMessage,
                    Message = message,
                    FromUserId = userId,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                context.MessageSupports.Add(newMessage);
                await context.SaveChangesAsync();
                return newMessage;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
