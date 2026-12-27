using RestaurantMenu.Domain.Common;

namespace RestaurantMenu.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    
    public int MenuId { get; set; }
    public Menu Menu { get; set; } = null!;

    public List<Dish> Dishes { get; set; } = new();
}