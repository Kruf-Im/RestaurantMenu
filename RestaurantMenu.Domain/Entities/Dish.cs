using RestaurantMenu.Domain.Common;

namespace RestaurantMenu.Domain.Entities;

public class Dish : BaseEntity
{
    public string Name { get; set; } =  null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int? WeightGrams { get; set; }
    public bool IsActive { get; set; } = true;
    
    public int? CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public List<Ingredient> Ingredients { get; set; } = new();
}