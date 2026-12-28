namespace RestaurantMenu.Application.Menus.Dtos;

public class MenuDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public List<CategoryDto> Categories { get; set; }  = new();
}