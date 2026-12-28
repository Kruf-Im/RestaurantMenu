using Microsoft.EntityFrameworkCore;
using RestaurantMenu.API.ExceptionHandling;
using RestaurantMenu.Application.Common.Interfaces;
using RestaurantMenu.Application.Menus;
using RestaurantMenu.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<DataSeeder>();

builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(MenuProfile).Assembly);
});
    
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }