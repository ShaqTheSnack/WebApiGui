using AutoMapper;
using WebApiGui.DTOs;
using WebApiGui.Models;

namespace WebApiGui.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(d => d.ProductTitles,
                    opt => opt.MapFrom(s => s.Products.Select(p => p.Title)));

            CreateMap<CategoryUpsertDto, Category>()
                .ForMember(d => d.Id, opt => opt.Ignore());

            CreateMap<Product, ProductDto>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Title));

            CreateMap<ProductUpsertDto, Product>()
                .ForMember(d => d.Id, o => o.Ignore());
        }
    }
}