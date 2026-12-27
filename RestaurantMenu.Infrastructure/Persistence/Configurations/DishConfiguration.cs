using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Infrastructure.Persistence.Configurations;

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.HasOne(d => d.Category)
            .WithMany(c => c.Dishes)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(d=>d.Ingredients)
            .WithMany(i => i.Dishes)
            .UsingEntity(j=>j.ToTable("DishIngredients"));
        
        builder.Property(c => c.Name)
            .HasMaxLength(150)
            .IsRequired();
        builder.Property(c => c.Description)
            .HasMaxLength(500);
        builder.Property(c => c.Price)
            .HasPrecision(10, 2);
    }
}