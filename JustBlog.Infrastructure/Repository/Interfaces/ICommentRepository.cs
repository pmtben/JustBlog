using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment, Guid>
    {
        IQueryable<Comment> GetAll();
        IQueryable<Comment> GetCommentsByPostIdAsync(Guid postId);
    }
}
