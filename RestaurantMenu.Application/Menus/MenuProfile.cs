using AutoMapper;
using RestaurantMenu.Application.Menus.Dtos;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Application.Menus;

public class MenuProfile : Profile
{
    public MenuProfile()
    {
        CreateMap<Menu, MenuSummaryDto>();
        CreateMap<Menu, MenuDetailsDto>()
            .ForMember(d=> d.Categories, o => 
                o.MapFrom(m=> m.Categories.Where(c=> c.IsActive).OrderBy(c=>c.Id)));
        CreateMap<Category, CategoryDto>()
            .ForMember(c=>c.Dishes, o=>
                o.MapFrom(m=> m.Dishes.Where(d=> d.IsActive).OrderBy(d => d.Id)));
        CreateMap<Dish, DishDto>()
            .ForMember(d => d.Ingredients, o => 
                o.MapFrom(s => s.Ingredients.Select(i => i.Name)));
    }
}