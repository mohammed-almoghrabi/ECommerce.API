using AutoMapper;
using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.JsonPatch;

using System.Net;
using static System.Reflection.Metadata.BlobBuilder;

namespace ECommerce.API.Repository
{
    public class ProductRepository:IProductsRepository
    {
        private readonly ProductsStoreContext _context;
        private readonly IMapper _mapper;

        public ProductRepository(ProductsStoreContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProductModel>> GetProductsAsync()
        {
            var records = await _context.Products.Include(x=>x.Categories).ToListAsync();
            return _mapper.Map<List<ProductModel>>(records);
        } 

        public async Task<ProductModel> GetProductById(int productId) 
        {
            var product=await _context.Products
                .Include(x=>x.Categories)
                .FirstOrDefaultAsync(x=>x.Id==productId);
            return _mapper.Map<ProductModel>(product);
        }

        public async Task<ProductModel> AddProduct(ProductModel productModel) 
        {

            var product=_mapper.Map<Product>(productModel);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            await _context.Entry(product).Reference(x => x.Categories).LoadAsync();
            return _mapper.Map<ProductModel>(product);
        }


        public async Task<ProductModel> UpdateProduct(int productid, ProductModel productModel)
        {
            var product = new Product()
            {
                Id = productid,
                Name = productModel.Name,
                Description = productModel.Description,
                Price = productModel.Price,
            };
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            productModel.Id = product.Id;

            return productModel;
        }

        public async Task DeleteProduct(int productid)
        {
            var product= new Product() { Id = productid };

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateProductPatch(int productId,JsonPatchDocument productmodle) 
        {
            var product= await _context.Products.FindAsync(productId);

            if(product != null) 
            {
                productmodle.ApplyTo(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ProductModel>> GetProductsByCategoryName(string categoryName)
        {
            var products = await _context.Products
            .Include(x=>x.Categories)
            .Where(x => x.Categories.CategoryName == categoryName).ToListAsync();

            return _mapper.Map<List<ProductModel>>(products);
        }
        public async Task<List<ProductViewModel>> GetProductsForClient(string categoryName)
        {
            var products = await _context.Products
                .Where(x => x.Categories.CategoryName == categoryName)
                .ToListAsync();

            return _mapper.Map<List<ProductViewModel>>(products);
        }
    }
}
