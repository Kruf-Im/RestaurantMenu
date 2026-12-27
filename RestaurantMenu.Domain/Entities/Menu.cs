using RestaurantMenu.Domain.Common;

namespace RestaurantMenu.Domain.Entities;

public class Menu : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Category> Categories { get; set; } = new();
}