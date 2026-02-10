using AutoMapper;
using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Repository
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly ProductsStoreContext _context;
        private readonly IMapper _mapper;

        public CategoriesRepository(ProductsStoreContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<CategoriesModel>> GetAllCategoriesAsync()
        {
            var records = await _context.Categories.ToListAsync();
            return _mapper.Map<List<CategoriesModel>>(records);
        }

        public async Task<CategoriesModel> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.Categories
                .Include(x => x.Products)
                .FirstOrDefaultAsync(x => x.CategoryId == categoryId);

            return _mapper.Map<CategoriesModel>(category);
        }
        public async Task<CategoriesModel> UpdateCategory(int categoryId, CategoriesModel categoriesModel)
        {

            var category = new Categories() 
            {
                CategoryId = categoryId,
                CategoryName=categoriesModel.CategoryName,
                CategoryDescription=categoriesModel.CategoryDescription,
            };
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            categoriesModel.CategoryId = categoryId;
            return categoriesModel;
        }
        public async Task UpdateCategoryPatch(int categoryId, JsonPatchDocument categoriesModel)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category != null)
            {
                categoriesModel.ApplyTo(category);
                await _context.SaveChangesAsync();
            }
        }


        public async Task<CategoriesModel> AddCategoryAsync(CategoriesModel categoryModel)
        {
            var category = _mapper.Map<Categories>(categoryModel);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return _mapper.Map<CategoriesModel>(category);
        }

        public async Task<bool> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products) 
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null) return false;

            if (category.Products.Any())
            {
                throw new Exception("لا يمكن حذف القسم لأنه يحتوي على منتجات مرتبطة. قم بنقل المنتجات أو حذفها أولاً.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }



    }
}
