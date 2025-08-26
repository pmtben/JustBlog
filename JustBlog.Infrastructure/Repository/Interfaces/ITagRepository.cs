using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface ITagRepository : IGenericRepository<Tag, string>
    {
        Task<List<Tag>> GetMostTags();
        Task<List<Tag>> GetTagsInPostAsync(Guid id);
    }
}
