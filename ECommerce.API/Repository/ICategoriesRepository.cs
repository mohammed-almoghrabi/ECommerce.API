using ECommerce.API.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace ECommerce.API.Repository
{
    public interface ICategoriesRepository
    {
        Task<List<CategoriesModel>> GetAllCategoriesAsync();
        Task<CategoriesModel> GetCategoryByIdAsync(int categoryId);
        Task<CategoriesModel> AddCategoryAsync(CategoriesModel categoryModel);
        Task<CategoriesModel> UpdateCategory(int categoryId, CategoriesModel categoriesModel);
        Task UpdateCategoryPatch(int categoryId, JsonPatchDocument categoriesModel);
        Task<bool> DeleteCategory(int id);

    }
}
