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
    public class UserRepository : GenericRepository<User, Guid>, IUserRepository
    {
        public UserRepository(BlogContext context) : base(context)
        {
        }

        public async Task<User> GetByCondition(string name, string pass)
        {
            return await _context.Users
                .Where(u => u.UserName == name && u.Password == pass)
                .FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByIdPostAsync(Guid id)
        {
            return await _context.Posts
                .Where(p => p.Id == id)
                .Select(p => p.User)
                .FirstOrDefaultAsync();
        }
    }
}
