using AutoMapper;
using Azure;
using JustBlog.Application.Dtos.BaseDto;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace JustBlog.Application.Services.Implementtations
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public PostService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddPostAsync(PostCreateDto postCreateDto)
        {
            var post = _mapper.Map<Post>(postCreateDto);
            post.Id = Guid.NewGuid();
            post.CreateDate = DateTime.Now;
            post.UpdateDate = DateTime.Now;
            post.IsPublish = false;
            post.PostTags = new List<PostTag>();

            // check tag exit
            if (postCreateDto.TagNames != null)
            {
                foreach (var t in postCreateDto.TagNames)
                {
                    var existingTag = await _unitOfWork.Tags.GetByIdAsync(t);
                    if (existingTag == null)
                    {
                        var newTag = new Tag { NameTag = t };
                        await _unitOfWork.Tags.AddAsync(newTag);
                        await _unitOfWork.SaveChangeAsync();
                    }

                    post.PostTags.Add(new PostTag { PostId = post.Id, TagName = t });
                }
            }

            await _unitOfWork.Posts.AddAsync(post);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeletePostAsync(Guid id)
        {
            var user = await _unitOfWork.Posts.GetByIdAsync(id);
            if (user != null)
            {
                await _unitOfWork.Posts.Delete(user);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
        {
            var posts = await _unitOfWork.Posts.GetAllAsync();
            var postDtos = _mapper.Map<IEnumerable<PostDto>>(posts);

            foreach (var postDto in postDtos)
            {
                postDto.Rate = await _unitOfWork.Rates.GetRateAsync(postDto.Id); // Gọi hàm lấy trung bình đánh giá
            }

            return postDtos;
        }

        public async Task<IEnumerable<PostDto>> GetLastestPost()
        {
            var posts = await _unitOfWork.Posts.GetLastestPost();
            var postsDto = _mapper.Map<IEnumerable<PostDto>>(posts);
            return postsDto;
        }

        public async Task<PostDetailDto> GetPostByIdAsync(Guid id)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(id);
            post.Viewer += 1;
            await _unitOfWork.Posts.Update(post);
            await _unitOfWork.SaveChangeAsync();

            var postDto = _mapper.Map<PostDetailDto>(post);

            postDto.Rate = await _unitOfWork.Rates.GetRateAsync(post.Id);
            postDto.Tags = await _unitOfWork.Tags.GetTagsInPostAsync(post.Id);
            var user = await _unitOfWork.Users.GetUserByIdPostAsync(post.Id);
            postDto.UserName = user.DisplayName;
            return postDto;
        }

        public async Task<IEnumerable<PostDto>> MostViewedPosts()
        {
            var posts = await _unitOfWork.Posts.MostViewedPosts();
            var postsDto = _mapper.Map<IEnumerable<PostDto>>(posts);
            return postsDto;
        }

        public async Task UpdatePostAsync(PostCreateDto postUpdateDto)
        {
            var post = _mapper.Map<Post>(postUpdateDto);
            post.UpdateDate = DateTime.Now;
            await _unitOfWork.Posts.Update(post);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task<PageResultDto<PostDto>> GetPostByCategoryAsync(string categoryName, int page, int pageSize)
        {
            var posts = await _unitOfWork.Posts.GetPostByCategoryAsync(categoryName);
            var postDtos = _mapper.Map<IEnumerable<PostDto>>(posts);

            foreach (var postDto in postDtos)
            {
                postDto.Rate = await _unitOfWork.Rates.GetRateAsync(postDto.Id); // Gọi hàm lấy trung bình đánh giá
            }

            var totalRecord = posts.Count();

            var data = postDtos.Skip((page - 1) * pageSize).Take(pageSize);
            return new PageResultDto<PostDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalRecord,
                Items = _mapper.Map<List<PostDto>>(data)
            };
        }

        public IEnumerable<PostUpdateDto> GetPostByUserId(Guid userId)
        {
            var posts = _unitOfWork.Posts.GetPostByUserId(userId).Include(p => p.PostTags);
            var postDtos = _mapper.Map<IEnumerable<PostUpdateDto>>(posts);
            return postDtos;
        }

        public async Task<PageResultDto<PostDto>> GetPostPageAsync(int page, int pageSize)
        {
            var query = await _unitOfWork.Posts.GetPostPublish();
            var postDtos = _mapper.Map<IEnumerable<PostDto>>(query);

            foreach (var postDto in postDtos)
            {
                postDto.Rate = await _unitOfWork.Rates.GetRateAsync(postDto.Id); // Gọi hàm lấy trung bình đánh giá
            }

            var totalRecord = query.Count();

            var data = postDtos.Skip((page - 1) * pageSize).Take(pageSize);

            return new PageResultDto<PostDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalRecord,
                Items = _mapper.Map<List<PostDto>>(data)
            };
        }

        public async Task PublishPostAsync(Guid id)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(id);
            post.IsPublish = true;
            _unitOfWork.Posts.Update(post);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task UnPublishPostAsync(Guid id)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(id);
            post.IsPublish = false;
            _unitOfWork.Posts.Update(post);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}