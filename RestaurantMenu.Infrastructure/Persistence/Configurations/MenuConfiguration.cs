using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Infrastructure.Persistence.Configurations;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.Property(m => m.Name)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(m => m.Description)
            .HasMaxLength(500);
    }
}