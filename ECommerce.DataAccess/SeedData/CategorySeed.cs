using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class CategorySeed : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new CategoryEntity
            {
                Id = SeedIds.ElectronicsId,
                Name = "Elektronik",
                Url = "elektronik",
                CreatedAt = createdAt
            },
            new CategoryEntity
            {
                Id = SeedIds.FashionId,
                Name = "Giyim & Moda",
                Url = "giyim-moda",
                CreatedAt = createdAt
            },
            new CategoryEntity
            {
                Id = SeedIds.SportsId,
                Name = "Spor & Outdoor",
                Url = "spor-outdoor",
                CreatedAt = createdAt
            },
            new CategoryEntity
            {
                Id = SeedIds.HomeId,
                Name = "Ev & Yaşam",
                Url = "ev-yasam",
                CreatedAt = createdAt
            },
            new CategoryEntity
            {
                Id = SeedIds.CosmeticsId,
                Name = "Kozmetik & Kişisel Bakım",
                Url = "kozmetik-kisisel-bakim",
                CreatedAt = createdAt
            },
            new CategoryEntity
            {
                Id = SeedIds.DailyDealsId,
                Name = "Günün Fırsatları 🔥",
                Url = "gunun-firsatlari",
                ClassName = "red",
                CreatedAt = createdAt
            });
    }
}
