using JustBlog.Application.Dtos.TagDto;
using JustBlog.Application.Services.Implementtations;
using JustBlog.Application.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllTags()
        {
            return Ok(await _tagService.GetAllTagsAsync());
        }

        [HttpPost]
        public async Task<ActionResult> CreateTag(TagCreateDto tagCreateDto)
        {
            await _tagService.AddTagAsync(tagCreateDto);
            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteTag(string id)
        {
            await _tagService.DeleteTagAsync(id);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTag(string id, TagCreateDto tagUpdateDto)
        {
            var tag = await _tagService.GetTagByIdAsync(id);
            if (tag == null)
            {
                return NotFound();
            }
            await _tagService.UpdateTagAsync(tagUpdateDto);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetTagById(string id)
        {
            var tagDto = await _tagService.GetTagByIdAsync(id);
            if (tagDto == null)
            {
                return NotFound();
            }
            return Ok(tagDto);
        }

        [HttpGet("mostTag")]
        public async Task<IActionResult> GetMostTags()
        {
            return Ok(await _tagService.GetMostTags());
        }
    }
}
