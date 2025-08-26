using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("{postId}")]
        public ActionResult GetAllCommentsInPost(Guid postId)
        {
            return Ok( _commentService.GetAllCommentsInPostAsync(postId));
        }

        [HttpGet]
        public ActionResult GetComment()
        {
            return Ok( _commentService.GetCommentAsync());
        }

        [HttpPost]
        public async Task<ActionResult> AddComment([FromBody] CommentCreateDto commentDto)
        {
            await _commentService.AddCommentAsync(commentDto);
            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteCommentAsync(Guid id)
        {
            await _commentService.DeleteCommentAsync(id);
            return Ok();
        }
    }
}
