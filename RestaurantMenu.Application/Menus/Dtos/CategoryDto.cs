namespace RestaurantMenu.Application.Menus.Dtos;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; }  = null!;
    public List<DishDto> Dishes { get; set; }  = new();
}