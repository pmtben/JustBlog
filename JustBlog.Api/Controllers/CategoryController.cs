using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustBlog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService ;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllCategories()
        {
            return Ok(await _categoryService.GetAllCategoriesAsync());
        }

        //[Authorize (Roles = "Blog Owner")]
        [HttpPost]
        public async Task<ActionResult> CreateCategory(CategoryCreateDto categoryCreateDto)
        {
            await _categoryService.AddCategoryAsync(categoryCreateDto);
            return Ok();
        }

        //[Authorize(Roles = "Blog Owner")]
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> DeleteCategory(string id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return Ok();
        }
    }
}
