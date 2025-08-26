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
    public class RateRepository : GenericRepository<Rate, (Guid, Guid)>, IRateRepository
    {
        public RateRepository(BlogContext context) : base(context)
        {
        }

        public async Task<float> GetRateAsync(Guid postId)
        {
            var scores = await _context.Rates
                    .Where(r => r.PostId == postId)
                    .Select(r => r.Score)
                    .ToListAsync(); // Chuyển kết quả về danh sách

            return scores.Any() ? (float)Math.Round(scores.Average(), 1) : 0; // Nếu có dữ liệu thì tính trung bình, nếu không thì trả về 0
        }
    }
}
