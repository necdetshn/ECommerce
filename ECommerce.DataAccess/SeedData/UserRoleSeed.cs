using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class UserRoleSeed : IEntityTypeConfiguration<UserRoleEntity>
{
    public void Configure(EntityTypeBuilder<UserRoleEntity> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new UserRoleEntity { UserId = SeedIds.AdminId, RoleId = 1, CreatedAt = createdAt },
            new UserRoleEntity { UserId = SeedIds.Seller1Id, RoleId = 2, CreatedAt = createdAt },
            new UserRoleEntity { UserId = SeedIds.Seller2Id, RoleId = 2, CreatedAt = createdAt });
    }
}
