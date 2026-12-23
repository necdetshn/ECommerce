using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.ConfigureSoftDelete();
        
        // Indexes
        builder.HasUniqueIndex(u => u.Name);
        builder.HasUniqueIndex(u => u.Email);

        // Properties
        builder.Property(u => u.Name).HasMaxLength(50);
        builder.Property(u => u.Email).HasMaxLength(254);
        builder.HasMoneyPrecision(u => u.Wallet);
        builder.Property(u => u.Wallet).HasDefaultValue(0m);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Users_Wallet", "[Wallet] >= 0");
        // Relationships
        builder.ConfigureCollection(u => u.Tokens, t => t.User, t => t.UserId);

        // Many-to-Many
        builder.HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity<UserRoleEntity>(
                link => link.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.NoAction),

                link => link.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.NoAction));
    }
}
