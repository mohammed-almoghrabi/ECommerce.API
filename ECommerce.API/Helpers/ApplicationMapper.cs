using AutoMapper;
using ECommerce.API.Data;
using ECommerce.API.Models;

namespace ECommerce.API.Helpers
{
    public class ApplicationMapper:Profile
    {
        public ApplicationMapper()
        {
            CreateMap<Product, ProductModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Categories.CategoryName))
                .ReverseMap()
                .ForMember(dest => dest.Categories, opt => opt.Ignore());//لتجنب اضافة قسم جديد خلال نقل الاسم

            CreateMap<Categories, CategoriesModel>().ReverseMap();
            CreateMap<Product, ProductViewModel>();
        }
    }
}
