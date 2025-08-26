using AutoMapper;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Dtos.TagDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Implementtations
{
    public class TagService : ITagService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public TagService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task AddTagAsync(TagCreateDto tagDto)
        {
            var tag = _mapper.Map<Tag>(tagDto);
            await _unitOfWork.Tags.AddAsync(tag);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteTagAsync(string tagDto)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(tagDto);
            if (tag != null)
            {
                _unitOfWork.Tags.Delete(tag);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task<IEnumerable<TagDto>> GetAllTagsAsync()
        {
            var tags = await _unitOfWork.Tags.GetAllAsync();
            return _mapper.Map<IEnumerable<TagDto>>(tags);
        }

        public async Task<IEnumerable<TagMostDto>> GetMostTags()
        {
            var mostTags = await _unitOfWork.Tags.GetMostTags();
            var mostTagsDto = _mapper.Map<IEnumerable<TagMostDto>>(mostTags);
            return mostTagsDto;
        }

        public async Task<TagDto> GetTagByIdAsync(string id)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(id);
            return _mapper.Map<TagDto>(tag);
        }

        public async Task UpdateTagAsync(TagCreateDto tagDto)
        {
            var tag = _mapper.Map<Tag>(tagDto);
            tag.UpdateDate = DateTime.Now;
            await _unitOfWork.Tags.Update(tag);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
