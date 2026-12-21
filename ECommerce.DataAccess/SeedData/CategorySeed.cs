using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class CategorySeed : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Category
            {
                Id = SeedIds.ElectronicsId,
                Name = "Elektronik",
                Url = "elektronik",
                CreatedAt = createdAt
            },
            new Category
            {
                Id = SeedIds.FashionId,
                Name = "Giyim & Moda",
                Url = "giyim-moda",
                CreatedAt = createdAt
            },
            new Category
            {
                Id = SeedIds.SportsId,
                Name = "Spor & Outdoor",
                Url = "spor-outdoor",
                CreatedAt = createdAt
            },
            new Category
            {
                Id = SeedIds.HomeId,
                Name = "Ev & Yaşam",
                Url = "ev-yasam",
                CreatedAt = createdAt
            },
            new Category
            {
                Id = SeedIds.CosmeticsId,
                Name = "Kozmetik & Kişisel Bakım",
                Url = "kozmetik-kisisel-bakim",
                CreatedAt = createdAt
            },
            new Category
            {
                Id = SeedIds.DailyDealsId,
                Name = "Günün Fırsatları 🔥",
                Url = "gunun-firsatlari",
                ClassName = "red",
                CreatedAt = createdAt
            });
    }
}
