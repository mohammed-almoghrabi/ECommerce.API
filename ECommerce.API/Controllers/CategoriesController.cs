using ECommerce.API.Models;
using ECommerce.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesRepository _categoriesRepository;
        private readonly IProductsRepository _productsRepository;

        public CategoriesController(ICategoriesRepository categoriesRepository ,IProductsRepository productsRepository)
        {
            _categoriesRepository = categoriesRepository;
            _productsRepository = productsRepository;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll()
        {
            var categorise = await _categoriesRepository.GetAllCategoriesAsync();
            return Ok(categorise);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoriseById([FromRoute] int id)
        {
            var categorise = await _categoriesRepository.GetCategoryByIdAsync(id);
            if (categorise == null)
            {
                return NotFound();
            }
            return Ok(categorise);
        }

        [HttpPost("")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> AddCategory([FromBody] CategoriesModel categoryModel)
        {
            var category = await _categoriesRepository.AddCategoryAsync(categoryModel);
            return CreatedAtAction(nameof(GetCategoriseById), new { id = category.CategoryId }, category);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoriesModel categoryModel, [FromRoute] int id)
        {
            var Updatecategory = await _categoriesRepository.UpdateCategory(id,categoryModel);

            if (Updatecategory == null)
            {
                return NotFound();
            }
            return Ok(Updatecategory);
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePatchCategory([FromBody] JsonPatchDocument categoriesModel, [FromRoute] int id) 
        {
            await _categoriesRepository.UpdateCategoryPatch(id,categoriesModel);
            return Ok();
        }

        [HttpGet("category/{categoryname}")]
        public async Task<IActionResult> GetProductsByCategory(string categoryname)
        {
            var result = await _productsRepository.GetProductsByCategoryName(categoryname);

            if (result == null || result.Count == 0)
            {
                return NotFound($"لا توجد منتجات تابعة للقسم: {categoryname}");
            }
            return Ok(result);
        }

        [HttpGet("categoryview/{categoryname}")]
        public async Task<IActionResult> GetProductsViewByCategory(string categoryname)
        {
            var result = await _productsRepository.GetProductsForClient(categoryname);

            if (result == null || result.Count == 0)
            {
                return NotFound($"لا توجد منتجات تابعة للقسم: {categoryname}");
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var category = await _categoriesRepository.DeleteCategory(id);
                if (!category) return NotFound("القسم غير موجود");

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); 
            }
        }



    }
}
