using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Context;
using JustBlog.Infrastructure.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Implementations
{
    public class CommentRepository : GenericRepository<Comment, Guid>, ICommentRepository
    {
        public CommentRepository(BlogContext context) : base(context)
        {
        }

        public IQueryable<Comment> GetAll()
        {
            return _context.Comments
                   .OrderByDescending(c => c.CreateDate); // Sắp xếp theo ngày tạo (mới nhất trước)
        }

        public IQueryable<Comment> GetCommentsByPostIdAsync(Guid postId)
        {
            return _context.Comments
                   .Where(c => c.PostId == postId)  // Lọc theo postId
                   .OrderByDescending(c => c.CreateDate); // Sắp xếp theo ngày tạo (mới nhất trước)
        }
    }
}
