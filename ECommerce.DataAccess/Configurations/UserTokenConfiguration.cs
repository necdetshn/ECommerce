using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class UserTokenConfiguration : IEntityTypeConfiguration<UserTokenEntity>
{
    public void Configure(EntityTypeBuilder<UserTokenEntity> builder)
    {
        // Properties
        builder.Property(t => t.CreatedIpAddress).HasMaxLength(45);
        builder.Property(t => t.UsedIpAddress).HasMaxLength(45);

        // Indexes
        builder.HasUniqueIndex(t => t.TokenHash);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_UserTokens_ExpiresAt", "[ExpiresAt] > [CreatedAt]");
    }
}
