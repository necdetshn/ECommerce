using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class FavoriteConfiguration : IEntityTypeConfiguration<FavoriteEntity>
{
    public void Configure(EntityTypeBuilder<FavoriteEntity> builder)
    {
        builder.ConfigureSoftDelete();

        // Primary Key
        builder.HasKey(f => new { f.UserId, f.ProductId });

        // Relationships
        builder.ConfigureReference(f => f.User, f => f.UserId);
        builder.ConfigureReference(f => f.Product, f => f.ProductId);
    }
}