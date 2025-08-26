using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Dtos.TagDto;
using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface ITagService
    {
        Task<IEnumerable<TagDto>> GetAllTagsAsync();
        Task AddTagAsync(TagCreateDto tag);
        Task UpdateTagAsync(TagCreateDto tag);
        Task DeleteTagAsync(string tag);
        Task<TagDto> GetTagByIdAsync(string id);
        Task<IEnumerable<TagMostDto>> GetMostTags();
    }
}
