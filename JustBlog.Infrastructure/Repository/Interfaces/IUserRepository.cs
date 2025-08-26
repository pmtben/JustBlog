using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, Guid>
    {
        Task<User> GetByCondition(string name, string pass);
        Task<User> GetUserByIdPostAsync(Guid id);
    }
}
