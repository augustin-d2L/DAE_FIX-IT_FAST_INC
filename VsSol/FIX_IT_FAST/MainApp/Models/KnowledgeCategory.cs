using System.Collections.Generic;

namespace MainApp.Models
{
    public class KnowledgeCategory
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ICollection<KnowledgeArticle> Articles { get; set; }
            = new List<KnowledgeArticle>();
    }
}
