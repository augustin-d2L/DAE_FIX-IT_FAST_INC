using MainApp.Data.Context;
using MainApp.Models;
using MainApp.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public class KnowledgeBaseService(
        IServiceScopeFactory scopeFactory,
        UserSession session) : IKnowledgeBaseService
    {
        private async Task<User> GetCurrentUserAsync(
            AppDbContext context)
        {
            if (!session.IsLoggedIn ||
                string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new UnauthorizedAccessException(
                    "Authentication is required.");
            }

            var user = await context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.Districts)
                .FirstOrDefaultAsync(u => u.Id == session.UserId);

            return user ?? throw new UnauthorizedAccessException(
                "User not found.");
        }

        private static void EnsurePermission(
            User user, Permission permission)
        {
            if (!user.HasPermission(permission))
            {
                throw new UnauthorizedAccessException(
                    "You do not have the required permission.");
            }
        }

        private static void EnsureCanCreate(User user)
        {
            EnsurePermission(user, Permission.VIEW_KNOWLEDGE_BASE);

            if (!user.HasPermission(Permission.CREATE_KNOWLEDGE_ARTICLE)
                && !user.HasPermission(Permission.MANAGE_KNOWLEDGE_BASE))
            {
                throw new UnauthorizedAccessException(
                    "You cannot create knowledge articles.");
            }
        }

        private static void EnsureCanManage(
            User user, KnowledgeArticle article)
        {
            EnsurePermission(user, Permission.VIEW_KNOWLEDGE_BASE);

            if (user.HasPermission(Permission.MANAGE_KNOWLEDGE_BASE))
                return;

            if (article.CreatedById == user.Id &&
                user.HasPermission(Permission.CREATE_KNOWLEDGE_ARTICLE))
                return;

            throw new UnauthorizedAccessException(
                "You cannot modify or delete this article.");
        }

        public async Task<List<KnowledgeCategory>> GetCategoriesAsync()
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);
            EnsurePermission(user, Permission.VIEW_KNOWLEDGE_BASE);

            return await context.KnowledgeCategories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<List<KnowledgeArticle>> SearchAsync(
            string? search = null,
            int? categoryId = null)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);
            EnsurePermission(user, Permission.VIEW_KNOWLEDGE_BASE);

            var query = context.KnowledgeArticles
                .AsNoTracking()
                .Include(a => a.Category)
                .Include(a => a.CreatedBy)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(
                    a => a.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var terms = search.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries);

                foreach (var term in terms)
                {
                    string value = term.ToLowerInvariant();

                    query = query.Where(a =>
                        a.Title.ToLower().Contains(value) ||
                        a.Problem.ToLower().Contains(value) ||
                        a.Solution.ToLower().Contains(value) ||
                        a.Keywords.ToLower().Contains(value) ||
                        a.Category.Name.ToLower().Contains(value));
                }
            }

            return await query
                .OrderByDescending(a => a.UpdatedAt)
                .ToListAsync();
        }

        public async Task<KnowledgeArticle?> GetByIdAsync(int id)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);
            EnsurePermission(user, Permission.VIEW_KNOWLEDGE_BASE);

            return await context.KnowledgeArticles
                .AsNoTracking()
                .Include(a => a.Category)
                .Include(a => a.CreatedBy)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        private static async Task ValidateAsync(
            AppDbContext context,
            KnowledgeArticle article)
        {
            if (string.IsNullOrWhiteSpace(article.Title) ||
                article.Title.Trim().Length > 200)
            {
                throw new InvalidOperationException(
                    "The title is required and must not exceed 200 characters.");
            }

            if (string.IsNullOrWhiteSpace(article.Problem) ||
                article.Problem.Trim().Length > 2000)
            {
                throw new InvalidOperationException(
                    "The problem is required and must not exceed 2000 characters.");
            }

            if (string.IsNullOrWhiteSpace(article.Solution) ||
                article.Solution.Trim().Length > 5000)
            {
                throw new InvalidOperationException(
                    "The solution is required and must not exceed 5000 characters.");
            }

            if ((article.Keywords?.Trim().Length ?? 0) > 500)
            {
                throw new InvalidOperationException(
                    "Keywords must not exceed 500 characters.");
            }

            bool categoryExists = await context.KnowledgeCategories
                .AnyAsync(c => c.Id == article.CategoryId);

            if (!categoryExists)
            {
                throw new InvalidOperationException(
                    "Please select a valid category.");
            }
        }

        private static async Task<Ticket> GetSourceTicketAsync(
            AppDbContext context, User user, int ticketId)
        {
            var ticket = await context.Tickets
                .AsNoTracking()
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                throw new InvalidOperationException(
                    "The source ticket was not found.");
            }

            bool canAccess =
                user.IsAdmin ||
                user.HasPermission(Permission.MANAGE_TICKETS) ||
                ticket.AssignedToId == user.Id ||
                ticket.CreatedById == user.Id;

            if (!canAccess)
            {
                throw new UnauthorizedAccessException(
                    "You cannot use this source ticket.");
            }

            if (ticket.TicketStatus != TicketStatus.RESOLVED &&
                ticket.TicketStatus != TicketStatus.CLOSED)
            {
                throw new InvalidOperationException(
                    "Only resolved or closed tickets can be used.");
            }

            return ticket;
        }

        public async Task<int> CreateAsync(KnowledgeArticle article)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);
            EnsureCanCreate(user);

            await ValidateAsync(context, article);

            if (article.SourceTicketId.HasValue)
            {
                await GetSourceTicketAsync(
                    context, user, article.SourceTicketId.Value);
            }

            var entity = new KnowledgeArticle
            {
                Title = article.Title.Trim(),
                Problem = article.Problem.Trim(),
                Solution = article.Solution.Trim(),
                Keywords = article.Keywords?.Trim() ?? string.Empty,
                CategoryId = article.CategoryId,
                CreatedById = user.Id,
                SourceTicketId = article.SourceTicketId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.KnowledgeArticles.Add(entity);
            await context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task UpdateAsync(KnowledgeArticle article)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);

            var entity = await context.KnowledgeArticles
                .FindAsync(article.Id);

            if (entity == null)
            {
                throw new InvalidOperationException(
                    "The article was not found.");
            }

            EnsureCanManage(user, entity);
            await ValidateAsync(context, article);

            entity.Title = article.Title.Trim();
            entity.Problem = article.Problem.Trim();
            entity.Solution = article.Solution.Trim();
            entity.Keywords = article.Keywords?.Trim() ?? string.Empty;
            entity.CategoryId = article.CategoryId;
            entity.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);

            var article = await context.KnowledgeArticles.FindAsync(id);

            if (article == null)
            {
                throw new InvalidOperationException(
                    "The article was not found.");
            }

            EnsureCanManage(user, article);

            context.KnowledgeArticles.Remove(article);
            await context.SaveChangesAsync();
        }

        public async Task<KnowledgeArticle> PrepareFromTicketAsync(
            int ticketId)
        {
            using var scope = scopeFactory.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await GetCurrentUserAsync(context);
            EnsureCanCreate(user);

            var ticket = await GetSourceTicketAsync(
                context, user, ticketId);

            string solution = string.Join(
                Environment.NewLine + Environment.NewLine,
                ticket.Comments
                    .Where(c => c.IsUseful)
                    .OrderBy(c => c.PostedAt)
                    .Select(c => c.Content));

            return new KnowledgeArticle
            {
                Title = ticket.Title.Length > 200
                    ? ticket.Title[..200]
                    : ticket.Title,
                Problem = ticket.Description,
                Solution = solution.Length > 5000
                    ? solution[..5000]
                    : solution,
                SourceTicketId = ticket.Id,
                CreatedById = user.Id
            };
        }
    }
}
