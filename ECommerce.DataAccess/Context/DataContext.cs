using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using File = ECommerce.Entities.Concrete.File;

namespace ECommerce.DataAccess.Context;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options){}

    public DbSet<Cart> Carts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<CouponHistory> CouponHistories { get; set; }
    public DbSet<CouponRule> CouponRules { get; set; }
    public DbSet<CouponUsage> CouponUsages { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<File> Files { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductHistory> ProductHistories { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<UserToken> UserTokens { get; set; }
    public DbSet<WalletTransaction> WalletTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);

        // Seed Data
       
        modelBuilder.Entity<WalletTransaction>().HasData(
            new WalletTransaction
            {
                Id = 1,
                UserId = 1,
                OrderId = null,
                Amount = 50000,
                CreatedAt = new DateTime(2026, 10, 28, 11, 11, 11, DateTimeKind.Utc),
            },
            new WalletTransaction
            {
                Id = 2,
                UserId = 2,
                OrderId = null,
                Amount = 50000,
                CreatedAt = new DateTime(2026, 10, 28, 11, 11, 11, DateTimeKind.Utc),
            },
            new WalletTransaction
            {
                Id = 3,
                UserId = 3,
                OrderId = null,
                Amount = 50000,
                CreatedAt = new DateTime(2026, 10, 28, 11, 11, 11, DateTimeKind.Utc),
            },
            new WalletTransaction
            {
                Id = 4,
                UserId = 4,
                OrderId = null,
                Amount = 50000,
                CreatedAt = new DateTime(2026, 10, 28, 11, 11, 11, DateTimeKind.Utc),
            },
            new WalletTransaction
            {
                Id = 5,
                UserId = 5,
                OrderId = null,
                Amount = 50000,
                CreatedAt = new DateTime(2026, 10, 28, 11, 11, 11, DateTimeKind.Utc),
        });

        modelBuilder.Entity<OrderStatusHistory>().HasData(
            new OrderStatusHistory
            {
                OrderId = 1,
                OrderStatuId = 1,
                CreatedAt =  new DateTime(2026, 11, 6, 5, 45, 10, DateTimeKind.Utc)
            },
            new OrderStatuHistory
            {
                OrderId = 2,
                OrderStatuId = 1,
                CreatedAt = new DateTime(2026, 11, 7, 7, 45, 10, DateTimeKind.Utc) 
            },
            new OrderStatuHistory
            {
                OrderId = 3,
                OrderStatuId = 1,
                CreatedAt = new DateTime(2026, 11, 7, 9, 45, 18, DateTimeKind.Utc)
        });
        

        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                UserId = 4,
                PaymentMethodId = 2,
                OrderStatuId = 1,
                CreatedAt = new DateTime(2026, 11, 6, 5, 45, 10, DateTimeKind.Utc)            
            },
            new Order
            {
                Id = 2,
                UserId = 5,
                PaymentMethodId = 2,
                OrderStatuId = 1,
                CreatedAt = new DateTime(2026, 11, 7, 7, 45, 10, DateTimeKind.Utc)            
            },
            new Order
            {
                Id = 3,
                UserId = 5,
                PaymentMethodId = 2,
                OrderStatuId = 1,
                CreatedAt = new DateTime(2026, 11, 7, 9, 45, 18, DateTimeKind.Utc)            
        });

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem
            {
                OrderId = 1,
                ProductId = 3,
                ProductName = "27 inç 165Hz Oyuncu Monitörü",
                ProductPrice = 6499.00,
                Quantity = 3,            
            },
            new OrderItem
            {
                OrderId = 1,
                ProductId = 1,
                ProductName = "Kablosuz Bluetooth Kulaklık",
                ProductPrice = 899.90,
                Quantity = 1,
            },
            new OrderItem
            {
                OrderId = 2,
                ProductId = 1,
                ProductName = "Kablosuz Bluetooth Kulaklık",
                ProductPrice = 899.90,
                Quantity = 5,
            },
            new OrderItem
            {
                OrderId = 3,
                ProductId = 10,
                ProductName = "Hakiki Deri Klasik Erkek Kemeri",
                ProductPrice = 280.00,
                Quantity = 4,
            },
            new OrderItem
            {
                OrderId = 3,
                ProductId = 15,
                ProductName = "Su Geçirmez Erkek Trekking Botu",
                ProductPrice = 2750.00,
                Quantity = 2,
        });
        
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "admin",
                Email = "admin@admin.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("admin145"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 2,
                Name = "seller1",
                Email = "seller1@seller1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("seller1"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 3,
                Name = "seller2",
                Email = "seller2@seller2.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("seller2"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 4,
                Name = "customer1",
                Email = "customer1@customer1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("customer1"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 5,
                Name = "customer2",
                Email = "customer2@custmer2.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("customer2"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 6,
                Name = "courier1",
                Email = "courier1@courier1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("courier1"))),
                IsEmailConfirmed = true,
                IsReceivedWelcomeEmail = true
            });

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Seller" },
            new Role { Id = 3, Name = "Customer" },
            new Role { Id = 4, Name = "Courier" });

        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { UserId = 1, RoleId = 1 },
            new UserRole { UserId = 2, RoleId = 2 }, 
            new UserRole { UserId = 3, RoleId = 2 },
            new UserRole { UserId = 4, RoleId = 3 },
            new UserRole { UserId = 5, RoleId = 3 }, 
            new UserRole { UserId = 6, RoleId = 4 }); 

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Elektronik", Url = "elektronik" },
            new Category { Id = 2, Name = "Giyim & Moda", Url = "giyim-moda" },
            new Category { Id = 3, Name = "Spor & Outdoor", Url = "spor-outdoor" },
            new Category { Id = 4, Name = "Ev & Yaşam", Url = "ev-yasam" },
            new Category { Id = 5, Name = "Kozmetik & Kişisel Bakım", Url = "kozmetik-kisisel-bakim" },
            new Category { Id = 6, Name = "Günün Fırsatları 🔥", Url = "gunun-firsatlari", ClassName = "red" });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Kablosuz Bluetooth Kulaklık",
                Url = "kablosuz-bluetooth-kulaklik",
                Price = 899.90,
                Stock = 25,
                SellerId = 2,
                Image = "k1.webp",
                Description = "Yüksek ses kalitesi ve 24 saat pil ömrü.",
                IsActive = true,
                IsHome = true,
                CategoryId = 1,
                IsOpportunity = true
            },
            new Product
            {
                Id = 2,
                Name = "Akıllı Saat Pro Titanyum",
                Url = "akilli-saat-pro-titanyum",
                Price = 2450.00,
                Stock = 15,
                SellerId = 2,
                Image = "k2.webp",
                Description = "Kalp atış hızı ve uyku takibi desteği.",
                IsActive = true,
                IsHome = false,
                CategoryId = 1
            },
            new Product
            {
                Id = 3,
                Name = "27 inç 165Hz Oyuncu Monitörü",
                Url = "27-inc-165hz-oyuncu-monitoru",
                Price = 6499.00,
                Stock = 8,
                SellerId = 2,
                Image = "k3.webp",
                Description = "1ms IPS panel FreeSync uyumlu.",
                IsActive = true,
                IsHome = true,
                CategoryId = 1
            },
            new Product
            {
                Id = 4,
                Name = "Kablosuz Gaming Mouse 16000 DPI",
                Url = "kablosuz-gaming-mouse-16000-dpi",
                Price = 650.00,
                Stock = 40,
                SellerId = 2,
                Image = "k4.webp",
                Description = "Ergonomik tasarım ve ayarlanabilir ağırlık.",
                IsActive = true,
                IsHome = false,
                CategoryId = 1
            },
            new Product
            {
                Id = 5,
                Name = "65W GaN Üç Çıkışlı Hızlı Şarj Cihazı",
                Url = "65w-gan-uc-cikisli-hizli-sarj-cihazi",
                Price = 690.00,
                Stock = 50,
                SellerId = 2,
                Image = "k5.webp",
                Description = "Laptop, tablet ve telefonları aynı anda şarj eder.",
                IsActive = true,
                IsHome = false,
                CategoryId = 1
            },
            new Product
            {
                Id = 6,
                Name = "Oversize Pamuklu Basic Tişört",
                Url = "oversize-pamuklu-basic-tisort",
                Price = 349.90,
                Stock = 60,
                SellerId = 2,
                Image = "k6.webp",
                Description = "%100 taranmış pamuk, nefes alan kumaş.",
                IsActive = true,
                IsHome = true,
                CategoryId = 2,
                IsOpportunity = true
            },
            new Product
            {
                Id = 7,
                Name = "Slim Fit Esnek Denim Kot Pantolon",
                Url = "slim-fit-esnek-denim-kot-pantolon",
                Price = 899.00,
                Stock = 30,
                SellerId = 2,
                Image = "k7.webp",
                Description = "Likralı rahat kumaş, taşlanmış mavi.",
                IsActive = true,
                IsHome = false,
                CategoryId = 2
            },
            new Product
            {
                Id = 8,
                Name = "Fermuarlı Kapüşonlu Sweatshirt",
                Url = "fermuarli-kapusonlu-sweatshirt",
                Price = 799.00,
                Stock = 25,
                SellerId = 2,
                Image = "k8.webp",
                Description = "3 iplik şardonlu sıcak tutan iç astar.",
                IsActive = true,
                IsHome = false,
                CategoryId = 2
            },
            new Product
            {
                Id = 9,
                Name = "Şişme Kışlık Erkek Montu",
                Url = "sisme-kislik-erkek-montu",
                Price = 2490.00,
                Stock = 10,
                SellerId = 2,
                Image = "k9.webp",
                Description = "Kaz tüyü dolgulu su itici dış yüzey.",
                IsActive = true,
                IsHome = false,
                CategoryId = 2
            },
            new Product
            {
                Id = 10,
                Name = "Hakiki Deri Klasik Erkek Kemeri",
                Url = "hakiki-deri-klasik-erkek-kemeri",
                Price = 280.00,
                Stock = 45,
                SellerId = 2,
                Image = "k10.webp",
                Description = "Paslanmaz çelik toka ve dayanıklı dikiş.",
                IsActive = true,
                IsHome = false,
                CategoryId = 2
            },
            new Product
            {
                Id = 11,
                Name = "20 kg Ayarlanabilir Döküm Dambıl Seti",
                Url = "20-kg-ayarlanabilir-dokum-dambil-seti",
                Price = 1850.00,
                Stock = 12,
                SellerId = 2,
                Image = "k11.webp",
                Description = "Çelik vidalı bar ve döküm plaka seti.",
                IsActive = true,
                IsHome = true,
                CategoryId = 3,
                IsOpportunity = true
            },
            new Product
            {
                Id = 12,
                Name = "Otomatik Kurulum Kamp Çadırı 3 Kişilik",
                Url = "otomatik-kurulum-kamp-cadiri-3-kisilik",
                Price = 3200.00,
                Stock = 6,
                SellerId = 2,
                Image = "k12.webp",
                Description = "Çift katmanlı su geçirmez ripstop kumaş.",
                IsActive = true,
                IsHome = true,
                CategoryId = 3
            },
            new Product
            {
                Id = 13,
                Name = "1 Litre Paslanmaz Çelik Vakumlu Termos",
                Url = "1-litre-paslanmaz-celik-vakumlu-termos",
                Price = 650.00,
                Stock = 35,
                SellerId = 2,
                Image = "k13.webp",
                Description = "24 saat sıcak ve soğuk tutma kapasitesi.",
                IsActive = true,
                IsHome = false,
                CategoryId = 3
            },
            new Product
            {
                Id = 14,
                Name = "Karbon Spin Olta Kamışı 240cm",
                Url = "karbon-spin-olta-kamisi-240cm",
                Price = 1450.00,
                Stock = 14,
                SellerId = 3,
                Image = "k14.webp",
                Description = "10-30g atar aralığında hassas uç aksiyonu.",
                IsActive = true,
                IsHome = false,
                CategoryId = 3
            },
            new Product
            {
                Id = 15,
                Name = "Su Geçirmez Erkek Trekking Botu",
                Url = "su-gecirmez-erkek-trekking-botu",
                Price = 2750.00,
                Stock = 18,
                SellerId = 3,
                Image = "k15.webp",
                Description = "Kaymaz tırtıklı taban ve bilek koruyucu gövde.",
                IsActive = true,
                IsHome = false,
                CategoryId = 3
            },
            new Product
            {
                Id = 16,
                Name = "Granit Döküm Wok Tava 28cm",
                Url = "granit-dokum-wok-tava-28cm",
                Price = 680.00,
                Stock = 22,
                SellerId = 3,
                Image = "k16.webp",
                Description = "Çizilmeye dirençli yanmaz yapışmaz yüzey.",
                IsActive = true,
                IsHome = true,
                CategoryId = 4,
                IsOpportunity = true
            },
            new Product
            {
                Id = 17,
                Name = "Borosilikat Cam French Press 600ml",
                Url = "borosilikat-cam-french-press-600ml",
                Price = 280.00,
                Stock = 30,
                SellerId = 3,
                Image = "k17.webp",
                Description = "Isıya dayanıklı cam ve paslanmaz çelik filtre.",
                IsActive = true,
                IsHome = false,
                CategoryId = 4
            },
            new Product
            {
                Id = 18,
                Name = "Çift Kişilik Yıkanmış Pamuk Nevresim Takımı",
                Url = "cift-kisilik-yikanmis-pamuk-nevresim-takimi",
                Price = 1250.00,
                Stock = 16,
                SellerId = 3,
                Image = "k18.webp",
                Description = "Yumuşak taşlanmış pamuk nefes alan kumaş.",
                IsActive = true,
                IsHome = false,
                CategoryId = 4
            },
            new Product
            {
                Id = 19,
                Name = "Dokunmatik Kısılabilir LED Masa Lambası",
                Url = "dokunmatik-kisilabilir-led-masa-lambasi",
                Price = 420.00,
                Stock = 28,
                SellerId = 3,
                Image = "k19.webp",
                Description = "3 renk ışık modu ve göz koruma teknolojisi.",
                IsActive = true,
                IsHome = false,
                CategoryId = 4
            },
            new Product
            {
                Id = 20,
                Name = "Paslanmaz Çelik Şef Bıçak Seti 5 Parça",
                Url = "paslanmaz-celik-sef-bicak-seti-5-parca",
                Price = 950.00,
                Stock = 20,
                SellerId = 3,
                Image = "k20.webp",
                Description = "Lazer bileme çelik gövde ve ahşap blok.",
                IsActive = true,
                IsHome = false,
                CategoryId = 4
            },
            new Product
            {
                Id = 21,
                Name = "Alüminyumsuz Stick Deodorant 75ml",
                Url = "aluminyumsuz-stick-deodorant-75ml",
                Price = 280.00,
                Stock = 50,
                SellerId = 3,
                Image = "k21.webp",
                Description = "Gözenekleri tıkamayan 48 saat ferah koruma.",
                IsActive = true,
                IsHome = true,
                CategoryId = 5,
                IsOpportunity = true
            },
            new Product
            {
                Id = 22,
                Name = "Çok Başlıklı Sakal ve Saç Şekillendirici",
                Url = "cok-baslikli-sakal-ve-sac-sekillendirici",
                Price = 890.00,
                Stock = 25,
                SellerId = 3,
                Image = "k22.webp",
                Description = "Paslanmaz bıçaklar ve 90 dakika kablosuz kullanım.",
                IsActive = true,
                IsHome = false,
                CategoryId = 5
            },
            new Product
            {
                Id = 23,
                Name = "Güneş Koruyucu Krem SPF 50+ 100ml",
                Url = "gunes-koruyucu-krem-spf-50-100ml",
                Price = 350.00,
                Stock = 60,
                SellerId = 3,
                Image = "k23.webp",
                Description = "Geniş spektrumlu UVA ve UVB filtreleri.",
                IsActive = true,
                IsHome = false,
                CategoryId = 5
            },
            new Product
            {
                Id = 24,
                Name = "Dökülme Karşıtı Kafeinli Şampuan 400ml",
                Url = "dokulme-karsiti-kafeinli-sampuan-400ml",
                Price = 240.00,
                Stock = 70,
                SellerId = 3,
                Image = "k24.webp",
                Description = "Saç köklerini güçlendiren biotin & kafein kompleksi.",
                IsActive = true,
                IsHome = true,
                CategoryId = 5
            },
            new Product
            {
                Id = 25,
                Name = "Nemlendirici Hyaluronik Asit Yüz Serumu",
                Url = "nemlendirici-hyaluronik-asit-yuz-serumu",
                Price = 420.00,
                Stock = 35,
                SellerId = 3,
                Image = "k25.webp",
                Description = "Cildi derinlemesine nemlendiren yoğun formül.",
                IsActive = true,
                IsHome = false,
                CategoryId = 5
            });
    }
}
