using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Application.Common.Interfaces;

namespace RestaurantMenu.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    
}