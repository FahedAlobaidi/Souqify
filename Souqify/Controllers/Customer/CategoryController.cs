using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Souqify.Application.DTOs.Category;
using Souqify.Application.Interfaces;

namespace Souqify.Controllers.Customer
{
    [Route("api/categories")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // CAT-6: the filter sidebar for one category. The page then calls GET /api/products with the ticked filters (CAT-5).
        [HttpGet("{slug}/filters")]
        public async Task<ActionResult<CategoryFiltersDto>> GetCategoryFilters(string slug)
        {
            return Ok(await _categoryService.GetCategoryFiltersAsync(slug));
        }
    }
}
