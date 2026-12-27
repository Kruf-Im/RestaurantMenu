using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Menu> Menus { get; }
    DbSet<Category> Categories { get; }
    DbSet<Dish> Dishes { get; }
    DbSet<Ingredient> Ingredients { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}