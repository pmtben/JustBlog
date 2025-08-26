using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Dtos.RateDto;
using JustBlog.Application.Services.Implementtations;
using JustBlog.Application.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RateController : ControllerBase
    {
        private readonly IRateService _rateService;

        public RateController(IRateService rateService)
        {
            _rateService = rateService;
        }

        [HttpGet("{postId}")]
        public async Task<ActionResult> GetRateInPost(Guid postId)
        {
            return Ok(await _rateService.GetRateAsync(postId));
        }

        [HttpPost]
        public async Task<ActionResult> AddComment([FromBody] RateDto rateDto)
        {
            await _rateService.AddRateAsync(rateDto);
            return Ok();
        }
    }
}
