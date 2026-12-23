using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class RoleSeed : IEntityTypeConfiguration<RoleEntity>
{
    public void Configure(EntityTypeBuilder<RoleEntity> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new RoleEntity { Id = 1, Name = "Admin", CreatedAt = createdAt },
            new RoleEntity { Id = 2, Name = "Seller", CreatedAt = createdAt },
            new RoleEntity { Id = 3, Name = "Customer", CreatedAt = createdAt },
            new RoleEntity { Id = 4, Name = "Courier", CreatedAt = createdAt });
    }
}
