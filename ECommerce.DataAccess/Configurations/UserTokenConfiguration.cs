using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class UserTokenConfiguration : IEntityTypeConfiguration<UserTokenEntity>
{
    public void Configure(EntityTypeBuilder<UserTokenEntity> builder)
    {
        // Indexes
        builder.HasUniqueIndex(t => t.TokenHash);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_UserTokens_ExpiresAt", "[ExpiresAt] > [CreatedAt]");
    }
}
