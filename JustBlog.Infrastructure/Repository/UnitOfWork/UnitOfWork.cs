using JustBlog.Infrastructure.Context;
using JustBlog.Infrastructure.Repository.Implementations;
using JustBlog.Infrastructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly BlogContext _context;

        public ICategoryRepository Categories { get; }
        public ICommentRepository Comments { get; }
        public IPostRepository Posts { get; }
        public IPostTagRepository PostTags { get; }
        public IRateRepository Rates { get; }
        public IRoleRepository Roles { get; }
        public ITagRepository Tags { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(BlogContext context)
        {
            _context = context;
            Categories = new CategoryRepository(_context); 
            Comments = new CommentRepository(_context);
            Posts = new PostRepository(_context);
            PostTags = new PostTagRepository(_context);
            Rates = new RateRepository(_context);
            Roles =  new RoleRepository(_context);
            Tags = new TagRepository(_context);
            Users = new UserRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
