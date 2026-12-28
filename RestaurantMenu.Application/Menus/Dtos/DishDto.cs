namespace RestaurantMenu.Application.Menus.Dtos;

public class DishDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int? WeightGrams { get; set; }
    public List<string> Ingredients { get; set; } = new();
}