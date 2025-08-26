using AutoMapper;
using JustBlog.Application.Dtos.RateDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Implementtations
{
    public class RateService : IRateService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public RateService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddRateAsync(RateDto rateDto)
        {
            var rate = _mapper.Map<Rate>(rateDto);
            await _unitOfWork.Rates.AddAsync(rate);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task<float> GetRateAsync(Guid postId)
        {
            return await _unitOfWork.Rates.GetRateAsync(postId);
        }
    }
}