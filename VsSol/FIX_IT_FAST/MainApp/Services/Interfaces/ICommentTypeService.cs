using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal interface ICommentTypeService
    {
        public IReadOnlyList<CommentType> GetAllCommentTypes();

        public IReadOnlyList<CommentType> GetNoteType();
    }
}
