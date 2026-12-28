using Microsoft.AspNetCore.Mvc;
using RestaurantMenu.Application.Menus;
using RestaurantMenu.Application.Menus.Dtos;

namespace RestaurantMenu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : Controller
{
    private readonly IMenuService _menuService;
    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }
    [HttpGet]
    public async Task<ActionResult<List<MenuSummaryDto>>> GetMenusAsync(CancellationToken cancellationToken = default)
    {
        return Ok(await _menuService.GetMenusAsync(cancellationToken));
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MenuDetailsDto>> GetMenuDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return Ok(await _menuService.GetMenuDetailsAsync(id, cancellationToken));
    }
}