using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using MainApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Windows.Media.Imaging;

namespace MainApp.Services
{
    public class TicketImageService(
        AppDbContext context,
        UserSession session) : ITicketImageService
    {
        public const int MaxImagesPerTicket = 5;

        public const int MaxImageSize = 5 * 1024 * 1024;
        private async Task<bool> CanAccessTicketAsync(int ticketId)
        {
            if (!session.IsLoggedIn ||
                session.IsWallboardOnly)
            {
                return false;
            }

            var ticket = await context.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                return false;
            }

            if (HasDirectTicketAccess(ticket))
            {
                return true;
            }

            var linkedTicketIds = await context.TicketRelateds
                .Where(r => r.TicketId == ticketId ||
                            r.TicketLinkId == ticketId)
                .Select(r => r.TicketId == ticketId
                    ? r.TicketLinkId
                    : r.TicketId)
                .ToListAsync();

            var linkedTickets = await context.Tickets
                .AsNoTracking()
                .Where(t => linkedTicketIds.Contains(t.Id))
                .ToListAsync();

            return linkedTickets.Any(HasDirectTicketAccess);
        }
        private bool HasDirectTicketAccess(Ticket ticket)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                return false;
            }

            if (session.IsWallboardOnly)
            {
                return false;
            }

            // Administrator or ticket manager
            if (session.IsAdmin ||
                session.HasPermission(Permission.MANAGE_TICKETS))
            {
                return true;
            }

            if (ticket.TicketStatus == TicketStatus.CLOSED)
            {
                return false;
            }

            // Assigned technician
            if (ticket.AssignedToId == session.UserId)
            {
                return true;
            }

            // Team leader
            if (session.HasPermission(Permission.ASSIGN_TICKET) &&
                session.UserLevel == ticket.Level)
            {
                return true;
            }

            // Technician accessing an available ticket
            if (session.HasPermission(Permission.TAKE_TICKET) &&
                ticket.AssignedToId == null &&
                ticket.TicketStatus != TicketStatus.RESOLVED)
            {
                if (session.UserLevel == null)
                {
                    return true;
                }

                if (session.UserLevel == ticket.Level)
                {
                    return ticket.Level != 2 ||
                           ticket.DistrictId == null ||
                           session.UserDistrictIds.Contains(ticket.DistrictId);
                }
            }

            return false;
        }
        public async Task<TicketImage> PrepareImageAsync(
            string filePath)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "You must be logged in.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The selected image was not found.");
            }

            var fileInfo = new FileInfo(filePath);

            if (fileInfo.Length == 0 ||
                fileInfo.Length > MaxImageSize)
            {
                throw new InvalidOperationException(
                    "The image must not exceed 5 MB and must not be empty.");
            }

            string extension = fileInfo.Extension.ToLowerInvariant();

            string contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => throw new InvalidOperationException(
                    "Only PNG and JPEG images are allowed.")
            };

            byte[] imageData = await File.ReadAllBytesAsync(filePath);

            ValidateImageData(imageData, contentType);

            return new TicketImage
            {
                FileName = fileInfo.Name,
                ContentType = contentType,
                ImageData = imageData,
                UploadedAt = DateTime.UtcNow,
                UploadedById = session.UserId
            };
        }

        internal static void ValidateImageData(
            byte[] imageData,
            string contentType)
        {
            if (imageData.Length == 0 ||
                imageData.Length > MaxImageSize)
            {
                throw new InvalidOperationException(
                    "Invalid image size.");
            }

            using var stream = new MemoryStream(imageData);

            var decoder = BitmapDecoder.Create(
                stream,
                BitmapCreateOptions.PreservePixelFormat,
                BitmapCacheOption.OnDemand);

            bool validFormat = contentType switch
            {
                "image/png" => decoder is PngBitmapDecoder,
                "image/jpeg" => decoder is JpegBitmapDecoder,
                _ => false
            };

            if (!validFormat || decoder.Frames.Count == 0)
            {
                throw new InvalidOperationException(
                    "Invalid image format.");
            }

            var frame = decoder.Frames[0];

            if (frame.PixelWidth > 8192 ||
                frame.PixelHeight > 8192)
            {
                throw new InvalidOperationException(
                    "The image dimensions are too large.");
            }
        }

        public async Task<List<TicketImage>> GetByTicketIdAsync(
    int ticketId)
        {
            if (!await CanAccessTicketAsync(ticketId))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to access this ticket.");
            }

            return await context.TicketImages
                .AsNoTracking()
                .Where(i => i.TicketId == ticketId)
                .Include(i => i.UploadedBy)
                .OrderBy(i => i.UploadedAt)
                .ThenBy(i => i.Id)
                .ToListAsync();
        }

        public async Task AddImagesAsync(
    int ticketId,
    IEnumerable<TicketImage> images)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "You must be logged in.");
            }

            if (!session.HasPermission(Permission.EDIT_TICKET))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to edit tickets.");
            }

            var ticket = await context.Tickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                throw new InvalidOperationException(
                    "Ticket not found.");
            }
            if (!HasDirectTicketAccess(ticket))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to access this ticket.");
            }
            var imageList = images.ToList();

            if (imageList.Count == 0)
                return;

            int existingCount = await context.TicketImages
                .CountAsync(i => i.TicketId == ticketId);

            if (existingCount + imageList.Count > MaxImagesPerTicket)
            {
                throw new InvalidOperationException(
                    $"A ticket cannot contain more than {MaxImagesPerTicket} images.");
            }

            var newImages = new List<TicketImage>();

            foreach (var image in imageList)
            {
                ValidateImageData(
                    image.ImageData,
                    image.ContentType);

                string fileName = Path.GetFileName(image.FileName);

                if (string.IsNullOrWhiteSpace(fileName) ||
                    fileName.Length > 255)
                {
                    throw new InvalidOperationException(
                        "Invalid image file name.");
                }

                newImages.Add(new TicketImage
                {
                    TicketId = ticketId,
                    FileName = fileName,
                    ContentType = image.ContentType,
                    ImageData = image.ImageData.ToArray(),
                    UploadedAt = DateTime.UtcNow,
                    UploadedById = session.UserId
                });
            }

            context.TicketImages.AddRange(newImages);

            try
            {
                await context.SaveChangesAsync();
            }
            catch
            {
                foreach (var image in newImages)
                {
                    context.Entry(image).State = EntityState.Detached;
                }

                throw;
            }
        }

        public async Task DeleteAsync(int imageId)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "You must be logged in.");
            }

            if (!session.HasPermission(Permission.EDIT_TICKET))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to edit tickets.");
            }

            var image = await context.TicketImages
                .FirstOrDefaultAsync(i => i.Id == imageId);

            if (image == null)
            {
                throw new InvalidOperationException(
                    "Image not found.");
            }
            var ticket = await context.Tickets
    .AsNoTracking()
    .FirstOrDefaultAsync(t => t.Id == image.TicketId);

            if (ticket == null || !HasDirectTicketAccess(ticket))
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to access this ticket.");
            }

            bool isOwner = image.UploadedById == session.UserId;

            bool canManageTickets =
                session.HasPermission(Permission.MANAGE_TICKETS);

            if (!isOwner && !canManageTickets)
            {
                throw new UnauthorizedAccessException(
                    "You do not have permission to delete this image.");
            }

            context.TicketImages.Remove(image);

            try
            {
                await context.SaveChangesAsync();
            }
            catch
            {
                context.Entry(image).State = EntityState.Unchanged;
                throw;
            }
        }
    }
}