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
    public class PostTagRepository : GenericRepository<PostTag, (Guid, string)>, IPostTagRepository
    {
        public PostTagRepository(BlogContext context) : base(context)
        {
        }
    }
}
