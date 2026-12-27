using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Infrastructure.Persistence.Configurations;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(i=>i.Name)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(i=>i.NormalizedName)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.HasIndex(i=>i.NormalizedName)
            .IsUnique();
    }
}