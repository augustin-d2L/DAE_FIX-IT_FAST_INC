using MainApp.Data.Context;
using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class CommentTypeService(AppDbContext context) : ICommentTypeService
    {
        public IReadOnlyList<CommentType> GetAllCommentTypes() =>
            context.CommentTypes.ToList();
    }
}
