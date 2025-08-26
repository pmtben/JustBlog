using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Context;
using JustBlog.Infrastructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Implementations
{
    public class RoleRepository : GenericRepository<Role, string>, IRoleRepository
    {
        public RoleRepository(BlogContext context) : base(context)
        {
        }
    }
}
