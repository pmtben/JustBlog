using JustBlog.Application.Dtos.RateDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface IRateService
    {
        Task AddRateAsync(RateDto rateDto);
        Task<float> GetRateAsync(Guid postId);
    }
}
