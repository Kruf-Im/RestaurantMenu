using RestaurantMenu.Domain.Common;

namespace RestaurantMenu.Domain.Entities;

public class Ingredient : BaseEntity
{
    public string Name { get; set; } = null!;
    public string NormalizedName { get; set; } = null!;
    
    public List<Dish> Dishes { get; set; } = new();
}