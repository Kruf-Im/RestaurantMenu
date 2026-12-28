using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantMenu.Application.Menus.Dtos;
using RestaurantMenu.Domain.Entities;
using RestaurantMenu.Infrastructure.Persistence;

namespace RestaurantMenu.Tests;

public class MenuEndpointTests : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly ApiFactory _apiFactory;
    private readonly HttpClient _client;
    private int _activeMenuId;
    private int _inactiveMenuId;

    public MenuEndpointTests(ApiFactory apiFactory)
    {
        _apiFactory = apiFactory;
        _client = _apiFactory.CreateClient();
    }
    public async Task InitializeAsync()
    {
        using var scope = _apiFactory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        await db.Database.ExecuteSqlRawAsync("TRUNCATE \"DishIngredients\", \"Dishes\", \"Categories\", \"Menus\", \"Ingredients\" RESTART IDENTITY CASCADE");
        var tomato = new Ingredient { Name = "Tomato", NormalizedName = "tomato" };

        var activeMenu = new Menu
        {
            Name = "Main menu",
            Categories =
            [
                new Category
                {
                    Name = "Salads",
                    Dishes =
                    [
                        new Dish { Name = "Greek salad", Price = 160m, Ingredients = [tomato] },
                        new Dish { Name = "Hidden dish", Price = 100m, IsActive = false }
                    ]
                },
                new Category { Name = "Hidden category", IsActive = false }
            ]
        };

        var inactiveMenu = new Menu { Name = "Old menu", IsActive = false };

        db.Menus.AddRange(activeMenu, inactiveMenu);
        await db.SaveChangesAsync();

        _activeMenuId = activeMenu.Id;
        _inactiveMenuId = inactiveMenu.Id;
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
    
    [Fact]
    public async Task GetMenu_ReturnsOnlyActiveMenu()
    {
        var menus = await _client.GetFromJsonAsync<List<MenuSummaryDto>>("/api/menu");
        
        var menu = Assert.Single(menus!);
        Assert.Equal("Main menu", menu.Name);
    }

    [Fact]
    public async Task GetMenuDetails_ExcludesInactiveCategoriesAndDishes()
    {
        var menus = await _client.GetFromJsonAsync<MenuDetailsDto>($"/api/menu/{_activeMenuId}");
        
        var category = Assert.Single(menus!.Categories);
        Assert.Equal("Salads", category.Name);
        
        var dish = Assert.Single(category.Dishes);
        Assert.Equal("Greek salad", dish.Name);
        Assert.Equal(["Tomato"],dish.Ingredients);
    }

    [Fact]
    public async Task GetMenuDetails_InactiveReturns404()
    {
        var response = await _client.GetAsync($"/api/menu/{_inactiveMenuId}");
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task GetMenuDetails_UnknownIdReturns404WithProblemDetails()
    {
        var response = await _client.GetAsync("/api/menu/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}