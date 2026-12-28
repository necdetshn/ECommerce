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
        builder.HasActiveUniqueIndex(u => u.Name);
        builder.HasActiveUniqueIndex(u => u.Email);

        // Properties
        builder.Property(u => u.Wallet).HasDefaultValue(0m);
        builder.Property(u => u.IsEmailConfirmed).HasDefaultValue(false);
        builder.Property(u => u.IsWelcomeEmailSent).HasDefaultValue(false);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Users_Wallet", "[Wallet] >= 0");

        // Many-to-Many
        builder.HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity<UserRoleEntity>(
                link => link.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId),

                link => link.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId));
    }
}
