using JustBlog.Application.Dtos.BaseDto;
using JustBlog.Application.Dtos.PostDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface IPostService
    {
        Task<IEnumerable<PostDto>> GetAllPostsAsync();
        Task<PostDetailDto> GetPostByIdAsync(Guid id);
        Task AddPostAsync(PostCreateDto post);
        Task UpdatePostAsync(PostCreateDto post);
        Task DeletePostAsync(Guid id);
        Task<IEnumerable<PostDto>> GetLastestPost();
        Task<IEnumerable<PostDto>> MostViewedPosts();
        Task<PageResultDto<PostDto>> GetPostByCategoryAsync(string categoryName, int page, int pageSize);
        IEnumerable<PostUpdateDto> GetPostByUserId(Guid userId);
        Task<PageResultDto<PostDto>> GetPostPageAsync(int page, int pageSize);
        Task PublishPostAsync(Guid id);
        Task UnPublishPostAsync(Guid id);
    }
}
