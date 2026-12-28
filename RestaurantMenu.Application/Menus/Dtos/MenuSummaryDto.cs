namespace RestaurantMenu.Application.Menus.Dtos;

public class MenuSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}