using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class RoleSeed : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Role { Id = 1, Name = "Admin", CreatedAt = createdAt },
            new Role { Id = 2, Name = "Seller", CreatedAt = createdAt },
            new Role { Id = 3, Name = "Customer", CreatedAt = createdAt },
            new Role { Id = 4, Name = "Courier", CreatedAt = createdAt });
    }
}
