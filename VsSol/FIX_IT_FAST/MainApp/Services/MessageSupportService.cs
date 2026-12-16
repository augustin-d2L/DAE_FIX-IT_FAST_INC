using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace MainApp.Services
{
    public class MessageSupportService(AppDbContext context) : IMessageSupportService
    {
        public int CountUnread()
        {
            return context.MessageSupports.Count(m => !m.IsRead);
        }

        public async Task<IEnumerable<MessageSupport>> GetMessages()
        {
            return await context.MessageSupports
                .Include(m => m.FromUser)
                .OrderBy(m => m.IsRead)
                .ThenByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<MessageSupport?> GetMessage(int messageId)
        {
            var message = await context.MessageSupports.Include(m => m.FromUser).FirstOrDefaultAsync(m => m.Id == messageId);

            if (message != null && !message.IsRead)
            {
                message.IsRead = true;
                await context.SaveChangesAsync();
            }

            return message;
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
