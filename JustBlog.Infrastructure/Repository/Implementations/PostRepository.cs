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
    public class PostRepository : GenericRepository<Post, Guid>, IPostRepository
    {
        public PostRepository(BlogContext context) : base(context)
        {
        }

        public async Task<List<Post>> GetLastestPost()
        {
            return await _context.Posts
                .OrderByDescending(p => p.CreateDate) // Sắp xếp giảm dần theo ngày tạo
                .ToListAsync();
        }

        public async Task<List<Post>> MostViewedPosts()
        {
            var mostViewedPosts = await _context.Posts
                .OrderByDescending(p => p.Viewer)
                .Take(5)
                .ToListAsync();

            return mostViewedPosts;
        }

        public async Task<List<Post>> GetPostByCategoryAsync(string categoryName)
        {
            return await _context.Posts
                .Where(p => p.CategoryName == categoryName && p.IsPublish == true) // Lọc theo CategoryName
                .OrderByDescending(p => p.CreateDate)       // Sắp xếp mới nhất trước
                .ToListAsync();
        }

        public IQueryable<Post> GetPostByUserId(Guid userId)
        {
            return _context.Posts
                .Where(p => p.UserId == userId) // Lọc theo UserId
                .OrderByDescending(p => p.CreateDate); // Sắp xếp mới nhất trước
        }

        public async Task<List<Post>> GetPostPublish()
        {
           return await _context.Posts
                .Where(p => p.IsPublish == true)
                .ToListAsync();
        }
    }
}
