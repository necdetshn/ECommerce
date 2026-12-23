using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class FileSeed : IEntityTypeConfiguration<FileEntity>
{
    public void Configure(EntityTypeBuilder<FileEntity> builder)
    {
        builder.HasData(
            CreateCover(SeedIds.Cover01Id, SeedIds.Seller1Id, "k1.webp", 10318),
            CreateCover(SeedIds.Cover02Id, SeedIds.Seller1Id, "k2.webp", 26598),
            CreateCover(SeedIds.Cover03Id, SeedIds.Seller1Id, "k3.webp", 34692),
            CreateCover(SeedIds.Cover04Id, SeedIds.Seller1Id, "k4.webp", 7616),
            CreateCover(SeedIds.Cover05Id, SeedIds.Seller1Id, "k5.webp", 6190),
            CreateCover(SeedIds.Cover06Id, SeedIds.Seller1Id, "k6.webp", 16972),
            CreateCover(SeedIds.Cover07Id, SeedIds.Seller1Id, "k7.webp", 10480),
            CreateCover(SeedIds.Cover08Id, SeedIds.Seller1Id, "k8.webp", 46098),
            CreateCover(SeedIds.Cover09Id, SeedIds.Seller1Id, "k9.webp", 33082),
            CreateCover(SeedIds.Cover10Id, SeedIds.Seller1Id, "k10.webp", 7806),
            CreateCover(SeedIds.Cover11Id, SeedIds.Seller1Id, "k11.webp", 30636),
            CreateCover(SeedIds.Cover12Id, SeedIds.Seller1Id, "k12.webp", 15700),
            CreateCover(SeedIds.Cover13Id, SeedIds.Seller1Id, "k13.webp", 11002),
            CreateCover(SeedIds.Cover14Id, SeedIds.Seller2Id, "k14.webp", 12440),
            CreateCover(SeedIds.Cover15Id, SeedIds.Seller2Id, "k15.webp", 31022),
            CreateCover(SeedIds.Cover16Id, SeedIds.Seller2Id, "k16.webp", 14946),
            CreateCover(SeedIds.Cover17Id, SeedIds.Seller2Id, "k17.webp", 12366),
            CreateCover(SeedIds.Cover18Id, SeedIds.Seller2Id, "k18.webp", 20066),
            CreateCover(SeedIds.Cover19Id, SeedIds.Seller2Id, "k19.webp", 7218),
            CreateCover(SeedIds.Cover20Id, SeedIds.Seller2Id, "k20.webp", 25784),
            CreateCover(SeedIds.Cover21Id, SeedIds.Seller2Id, "k21.webp", 10686),
            CreateCover(SeedIds.Cover22Id, SeedIds.Seller2Id, "k22.webp", 7002),
            CreateCover(SeedIds.Cover23Id, SeedIds.Seller2Id, "k23.webp", 7202),
            CreateCover(SeedIds.Cover24Id, SeedIds.Seller2Id, "k24.webp", 11366),
            CreateCover(SeedIds.Cover25Id, SeedIds.Seller2Id, "k25.webp", 21080));
    }

    private static FileEntity CreateCover(Guid id, Guid sellerId, string fileName, long fileSize)
    {
        return new FileEntity
        {
            Id = id,
            UserId = sellerId,
            OriginalName = fileName,
            FileName = fileName,
            Extension = ".webp",
            ContentType = "image/webp",
            DiskPath = $"image/product/{fileName}",
            WebRoute = $"/image/product/{fileName}",
            FileSize = fileSize,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
    }
}
