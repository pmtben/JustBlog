using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface IPostRepository : IGenericRepository<Post, Guid>
    {
        Task<List<Post>> GetLastestPost();
        Task<List<Post>> MostViewedPosts();
        Task<List<Post>> GetPostByCategoryAsync(string categoryName);
        IQueryable<Post> GetPostByUserId(Guid userId);
        Task<List<Post>> GetPostPublish();
    }
}
