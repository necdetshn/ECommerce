using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.SeedData;

public class ProductSeed : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new ProductEntity
            {
                Id = SeedIds.Product01Id,
                Name = "Kablosuz Bluetooth Kulaklık",
                Url = "kablosuz-bluetooth-kulaklik",
                Price = 899.90m,
                Stock = 25,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover01Id,
                Description = "Yüksek ses kalitesi ve 24 saat pil ömrü.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.ElectronicsId,
                IsOpportunity = true,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product02Id,
                Name = "Akıllı Saat Pro Titanyum",
                Url = "akilli-saat-pro-titanyum",
                Price = 2450.00m,
                Stock = 15,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover02Id,
                Description = "Kalp atış hızı ve uyku takibi desteği.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.ElectronicsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product03Id,
                Name = "27 inç 165Hz Oyuncu Monitörü",
                Url = "27-inc-165hz-oyuncu-monitoru",
                Price = 6499.00m,
                Stock = 8,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover03Id,
                Description = "1ms IPS panel FreeSync uyumlu.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.ElectronicsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product04Id,
                Name = "Kablosuz Gaming Mouse 16000 DPI",
                Url = "kablosuz-gaming-mouse-16000-dpi",
                Price = 650.00m,
                Stock = 40,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover04Id,
                Description = "Ergonomik tasarım ve ayarlanabilir ağırlık.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.ElectronicsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product05Id,
                Name = "65W GaN Üç Çıkışlı Hızlı Şarj Cihazı",
                Url = "65w-gan-uc-cikisli-hizli-sarj-cihazi",
                Price = 690.00m,
                Stock = 50,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover05Id,
                Description = "Laptop, tablet ve telefonları aynı anda şarj eder.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.ElectronicsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product06Id,
                Name = "Oversize Pamuklu Basic Tişört",
                Url = "oversize-pamuklu-basic-tisort",
                Price = 349.90m,
                Stock = 60,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover06Id,
                Description = "%100 taranmış pamuk, nefes alan kumaş.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.FashionId,
                IsOpportunity = true,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product07Id,
                Name = "Slim Fit Esnek Denim Kot Pantolon",
                Url = "slim-fit-esnek-denim-kot-pantolon",
                Price = 899.00m,
                Stock = 30,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover07Id,
                Description = "Likralı rahat kumaş, taşlanmış mavi.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.FashionId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product08Id,
                Name = "Fermuarlı Kapüşonlu Sweatshirt",
                Url = "fermuarli-kapusonlu-sweatshirt",
                Price = 799.00m,
                Stock = 25,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover08Id,
                Description = "3 iplik şardonlu sıcak tutan iç astar.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.FashionId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product09Id,
                Name = "Şişme Kışlık Erkek Montu",
                Url = "sisme-kislik-erkek-montu",
                Price = 2490.00m,
                Stock = 10,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover09Id,
                Description = "Kaz tüyü dolgulu su itici dış yüzey.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.FashionId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product10Id,
                Name = "Hakiki Deri Klasik Erkek Kemeri",
                Url = "hakiki-deri-klasik-erkek-kemeri",
                Price = 280.00m,
                Stock = 45,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover10Id,
                Description = "Paslanmaz çelik toka ve dayanıklı dikiş.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.FashionId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product11Id,
                Name = "20 kg Ayarlanabilir Döküm Dambıl Seti",
                Url = "20-kg-ayarlanabilir-dokum-dambil-seti",
                Price = 1850.00m,
                Stock = 12,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover11Id,
                Description = "Çelik vidalı bar ve döküm plaka seti.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.SportsId,
                IsOpportunity = true,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product12Id,
                Name = "Otomatik Kurulum Kamp Çadırı 3 Kişilik",
                Url = "otomatik-kurulum-kamp-cadiri-3-kisilik",
                Price = 3200.00m,
                Stock = 6,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover12Id,
                Description = "Çift katmanlı su geçirmez ripstop kumaş.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.SportsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product13Id,
                Name = "1 Litre Paslanmaz Çelik Vakumlu Termos",
                Url = "1-litre-paslanmaz-celik-vakumlu-termos",
                Price = 650.00m,
                Stock = 35,
                SellerId = SeedIds.Seller1Id,
                CoverImageId = SeedIds.Cover13Id,
                Description = "24 saat sıcak ve soğuk tutma kapasitesi.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.SportsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product14Id,
                Name = "Karbon Spin Olta Kamışı 240cm",
                Url = "karbon-spin-olta-kamisi-240cm",
                Price = 1450.00m,
                Stock = 14,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover14Id,
                Description = "10-30g atar aralığında hassas uç aksiyonu.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.SportsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product15Id,
                Name = "Su Geçirmez Erkek Trekking Botu",
                Url = "su-gecirmez-erkek-trekking-botu",
                Price = 2750.00m,
                Stock = 18,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover15Id,
                Description = "Kaymaz tırtıklı taban ve bilek koruyucu gövde.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.SportsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product16Id,
                Name = "Granit Döküm Wok Tava 28cm",
                Url = "granit-dokum-wok-tava-28cm",
                Price = 680.00m,
                Stock = 22,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover16Id,
                Description = "Çizilmeye dirençli yanmaz yapışmaz yüzey.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.HomeId,
                IsOpportunity = true,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product17Id,
                Name = "Borosilikat Cam French Press 600ml",
                Url = "borosilikat-cam-french-press-600ml",
                Price = 280.00m,
                Stock = 30,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover17Id,
                Description = "Isıya dayanıklı cam ve paslanmaz çelik filtre.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.HomeId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product18Id,
                Name = "Çift Kişilik Yıkanmış Pamuk Nevresim Takımı",
                Url = "cift-kisilik-yikanmis-pamuk-nevresim-takimi",
                Price = 1250.00m,
                Stock = 16,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover18Id,
                Description = "Yumuşak taşlanmış pamuk nefes alan kumaş.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.HomeId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product19Id,
                Name = "Dokunmatik Kısılabilir LED Masa Lambası",
                Url = "dokunmatik-kisilabilir-led-masa-lambasi",
                Price = 420.00m,
                Stock = 28,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover19Id,
                Description = "3 renk ışık modu ve göz koruma teknolojisi.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.HomeId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product20Id,
                Name = "Paslanmaz Çelik Şef Bıçak Seti 5 Parça",
                Url = "paslanmaz-celik-sef-bicak-seti-5-parca",
                Price = 950.00m,
                Stock = 20,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover20Id,
                Description = "Lazer bileme çelik gövde ve ahşap blok.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.HomeId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product21Id,
                Name = "Alüminyumsuz Stick Deodorant 75ml",
                Url = "aluminyumsuz-stick-deodorant-75ml",
                Price = 280.00m,
                Stock = 50,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover21Id,
                Description = "Gözenekleri tıkamayan 48 saat ferah koruma.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.CosmeticsId,
                IsOpportunity = true,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product22Id,
                Name = "Çok Başlıklı Sakal ve Saç Şekillendirici",
                Url = "cok-baslikli-sakal-ve-sac-sekillendirici",
                Price = 890.00m,
                Stock = 25,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover22Id,
                Description = "Paslanmaz bıçaklar ve 90 dakika kablosuz kullanım.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.CosmeticsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product23Id,
                Name = "Güneş Koruyucu Krem SPF 50+ 100ml",
                Url = "gunes-koruyucu-krem-spf-50-100ml",
                Price = 350.00m,
                Stock = 60,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover23Id,
                Description = "Geniş spektrumlu UVA ve UVB filtreleri.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.CosmeticsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product24Id,
                Name = "Dökülme Karşıtı Kafeinli Şampuan 400ml",
                Url = "dokulme-karsiti-kafeinli-sampuan-400ml",
                Price = 240.00m,
                Stock = 70,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover24Id,
                Description = "Saç köklerini güçlendiren biotin & kafein kompleksi.",
                IsActive = true,
                IsOnHomePage = true,
                CategoryId = SeedIds.CosmeticsId,
                CreatedAt = createdAt
            },
            new ProductEntity
            {
                Id = SeedIds.Product25Id,
                Name = "Nemlendirici Hyaluronik Asit Yüz Serumu",
                Url = "nemlendirici-hyaluronik-asit-yuz-serumu",
                Price = 420.00m,
                Stock = 35,
                SellerId = SeedIds.Seller2Id,
                CoverImageId = SeedIds.Cover25Id,
                Description = "Cildi derinlemesine nemlendiren yoğun formül.",
                IsActive = true,
                IsOnHomePage = false,
                CategoryId = SeedIds.CosmeticsId,
                CreatedAt = createdAt
            });
    }
}
