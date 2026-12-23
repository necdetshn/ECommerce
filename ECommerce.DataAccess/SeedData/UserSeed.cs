using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class UserSeed : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new UserEntity
            {
                Id = SeedIds.AdminId,
                Name = "admin",
                Email = "admin@admin.com",
                PasswordHash = "C73732CFC62237DEC1AE678A6600316600F581149356F6E1FD515B37E8FA1437",
                IsEmailConfirmed = true,
                IsWelcomeEmailSent = true,
                CreatedAt = createdAt
            },
            new UserEntity
            {
                Id = SeedIds.Seller1Id,
                Name = "seller1",
                Email = "seller1@seller1.com",
                PasswordHash = "29E29D4BBF0741F9BC368BF5DF07DFB9EEE63EA36271D42013E02B61196FB8BD",
                IsEmailConfirmed = true,
                IsWelcomeEmailSent = true,
                CreatedAt = createdAt
            },
            new UserEntity
            {
                Id = SeedIds.Seller2Id,
                Name = "seller2",
                Email = "seller2@seller2.com",
                PasswordHash = "FAA48F6EB524A11EBBAB52A9DA43CC9FEDF3DA15376FE47A5A3A5CDC98AC2E44",
                IsEmailConfirmed = true,
                IsWelcomeEmailSent = true,
                CreatedAt = createdAt
            });
    }
}