using MainApp.Data.Context;
using MainApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services
{
    internal class CommentService(AppDbContext context) : ICommentService
    {
        public async Task<int> AddCommentAsync(Comment comment)
        {
            context.Comments.Add(comment);
            await context.SaveChangesAsync();
            return comment.Id;
        }

        public IReadOnlyList<Comment> GetAllCommentsByTicketId(int id) =>
            context.Comments.Where(c => c.TicketId == id)
            .Include(c => c.User)
            .ToList();
    }
}
