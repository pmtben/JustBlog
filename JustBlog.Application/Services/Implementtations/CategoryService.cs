using AutoMapper;
using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Implementtations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddCategoryAsync(CategoryCreateDto categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteCategoryAsync(string categoryName)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(categoryName);
            if (category != null)
            {
                await _unitOfWork.Categories.Delete(category);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var categoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(categories);
            return categoriesDto;
        }
    }
}
