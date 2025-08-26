using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface IRateRepository : IGenericRepository<Rate, (Guid, Guid)>
    {
        Task<float> GetRateAsync(Guid postId);
    }
}
