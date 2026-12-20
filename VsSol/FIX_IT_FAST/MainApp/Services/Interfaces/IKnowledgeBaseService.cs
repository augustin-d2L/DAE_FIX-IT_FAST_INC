using MainApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MainApp.Services
{
    public interface IKnowledgeBaseService
    {
        Task<List<KnowledgeCategory>> GetCategoriesAsync();

        Task<List<KnowledgeArticle>> SearchAsync(
            string? search = null,
            int? categoryId = null);

        Task<KnowledgeArticle?> GetByIdAsync(int id);

        Task<int> CreateAsync(KnowledgeArticle article);

        Task UpdateAsync(KnowledgeArticle article);

        Task DeleteAsync(int id);

        Task<KnowledgeArticle> PrepareFromTicketAsync(int ticketId);
    }
}
