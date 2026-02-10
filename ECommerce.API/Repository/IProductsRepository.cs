using ECommerce.API.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace ECommerce.API.Repository
{
    public interface IProductsRepository
    {
        Task<List<ProductModel>> GetProductsAsync();
        Task<ProductModel> GetProductById(int ProductId);
        Task<ProductModel> AddProduct(ProductModel productModel);
        Task<ProductModel> UpdateProduct(int productid, ProductModel productModel);
        Task DeleteProduct(int productid);
        Task UpdateProductPatch(int productId, JsonPatchDocument productmodle);
        Task<List<ProductModel>> GetProductsByCategoryName(string categoryName);
        Task<List<ProductViewModel>> GetProductsForClient(string categoryName);
    }
}
