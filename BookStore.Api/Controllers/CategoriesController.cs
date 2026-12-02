using BookStore.Api.Models;
using BookStore.Api.DTOs;
using BookStore.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace BookStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController:ControllerBase
    {
        private readonly ICategoryRepository _categoryRepo;
        public CategoriesController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryRepo.GetAllAsync();
            var result = categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name
            });
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var category = new Category { Name = dto.Name };
            await _categoryRepo.AddAsync(category);
            var response = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
            return Ok(response);
        }
    }
}
