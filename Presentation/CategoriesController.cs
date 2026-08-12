using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IServiceManager _services;

        public CategoriesController(IServiceManager services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _services.CategoryService
                .GetAllCategoriesAsync(false);

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOneCategory([FromRoute] int id)
        {
            var category = await _services.CategoryService
                .GetOneCategoryByIdAsync(id, false);

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            await _services.CategoryService
                .CreateOneCategoryAsync(category);

            return StatusCode(201, category);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(
            [FromRoute] int id,
            [FromBody] Category category)
        {
            await _services.CategoryService
                .UpdateOneCategoryAsync(id, category, true);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id)
        {
            await _services.CategoryService
                .DeleteOneCategoryAsync(id, false);

            return NoContent();
        }
    }
}