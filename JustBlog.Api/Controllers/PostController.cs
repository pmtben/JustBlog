using AutoMapper;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Services.Implementtations;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPut("publish/{id}")]
        public async Task<ActionResult> PublishPost(Guid id)
        {
            await _postService.PublishPostAsync(id);
            return Ok(new { message = "Cập nhật trạng thái thành công!" });
        }

        [HttpPut("unpublish/{id}")]
        public async Task<ActionResult> UnPublishPost(Guid id)
        {
            await _postService.UnPublishPostAsync(id);
            return Ok(new { message = "Cập nhật trạng thái thành công!" });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetPostById(Guid id)
        {
            var postDto = await _postService.GetPostByIdAsync(id);
            if (postDto == null)
            {
                return NotFound();
            }
            return Ok(postDto);
        }

        [HttpGet("user/{userId}")]
        public ActionResult GetPostByUserId(Guid userId)
        {
            return Ok( _postService.GetPostByUserId(userId));
        }

        [HttpGet]
        public async Task<ActionResult> GetAllPosts()
        {
            return Ok(await _postService.GetAllPostsAsync());
        }

        [HttpGet("MostViewedPosts")]
        public async Task<ActionResult> MostViewedPosts()
        {
            return Ok(await _postService.MostViewedPosts());
        }

        [HttpGet("category/{categoryName}/page/{page}/{pageSize}")]
        public async Task<ActionResult> GetPostByCategoryAsync(string categoryName, int page, int pageSize)
        {
            return Ok(await _postService.GetPostByCategoryAsync(categoryName, page, pageSize));
        }


        [HttpPost]
        public async Task<ActionResult> CreatePost(PostCreateDto postCreateDto)
        {
            await _postService.AddPostAsync(postCreateDto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePost(Guid id, PostCreateDto postUpdateDto)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            await _postService.UpdatePostAsync(postUpdateDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePost(Guid id)
        {
            await _postService.DeletePostAsync(id);
            return Ok();
        }

        [HttpGet("page/{page}/{pageSize}")]
        public async Task<ActionResult> GetPostPage(int page, int pageSize)
        {
            var post = await _postService.GetPostPageAsync(page, pageSize);
            return Ok(post);
        }
    }
}
