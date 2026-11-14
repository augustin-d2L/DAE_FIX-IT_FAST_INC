using MainApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal interface ICommentService
    {
        public Task<int> AddCommentAsync(Comment comment);

        public IReadOnlyList<Comment> GetAllCommentsByTicketId(int id);
    }
}
