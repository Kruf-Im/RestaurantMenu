using RestaurantMenu.Application.Menus.Dtos;

namespace RestaurantMenu.Application.Menus;

public interface IMenuService
{
    Task<List<MenuSummaryDto>> GetMenusAsync(CancellationToken cancellationToken = default);
    Task<MenuDetailsDto> GetMenuDetailsAsync(int id, CancellationToken cancellationToken = default);
}