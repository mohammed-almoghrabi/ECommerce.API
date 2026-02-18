using ECommerce.API.Models;
using ECommerce.API.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsRepository _productsRepository;

        public ProductsController(IProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }

        [HttpGet("")]

        public async Task<IActionResult> GetProducts()
        {
            var products = await _productsRepository.GetProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById([FromRoute] int id)
        {
            var product = await _productsRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost("")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct([FromBody] ProductModel productModel) 
        {
            var product= await _productsRepository.AddProduct(productModel);
            return CreatedAtAction(nameof(GetProductById), new {id=product.Id},product);
        }

        // لا تنسى الPATCH
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductModel productModel,[FromRoute]int id)
        {
            var Updateproduct = await _productsRepository.UpdateProduct(id,productModel);

            if(Updateproduct == null) 
            {  
                return NotFound(); 
            }
            return Ok(Updateproduct);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int id)
        {
            await _productsRepository.DeleteProduct(id);
            return Ok();
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PatchProduct([FromBody] JsonPatchDocument productModel, [FromRoute] int id) 
        {
            await _productsRepository.UpdateProductPatch(id,productModel);
            return Ok();
        }


    }
}
