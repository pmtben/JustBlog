using JustBlog.Infrastructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        ICommentRepository Comments { get; }
        IPostRepository Posts { get; }
        IPostTagRepository PostTags { get; }
        IRateRepository Rates { get; }
        IRoleRepository Roles { get; }
        ITagRepository Tags { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangeAsync();
    }
}
