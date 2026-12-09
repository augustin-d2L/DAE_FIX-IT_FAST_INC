using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.Interfaces
{
    public interface ITicketImageService
    {
        Task<TicketImage> PrepareImageAsync(string filePath);

        Task<List<TicketImage>> GetByTicketIdAsync(int ticketId);

        Task AddImagesAsync(
            int ticketId,
            IEnumerable<TicketImage> images);

        Task DeleteAsync(int imageId);
    }
}
