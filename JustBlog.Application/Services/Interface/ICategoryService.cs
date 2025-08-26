using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task AddCategoryAsync(CategoryCreateDto category);
        Task DeleteCategoryAsync(string categoryName);
    }
}
