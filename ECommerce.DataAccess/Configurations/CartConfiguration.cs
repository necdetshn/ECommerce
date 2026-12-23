using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<CartEntity>
{
    public void Configure(EntityTypeBuilder<CartEntity> builder)
    {
        builder.ConfigureSoftDelete();
        
        // Primary Key
        builder.HasKey(x => new { x.UserId, x.ProductId });

        // Relationships
        builder.ConfigureReference(c => c.User, c => c.UserId);
        builder.ConfigureReference(c => c.Product, c => c.ProductId);

        // Check Constraints
        builder.ConfigureCheckConstraint("Ck_Cart_Quantity", "[Quantity] >= 1");
    }
}