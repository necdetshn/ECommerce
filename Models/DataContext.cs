using System.Security.Cryptography;
using System.Text;
using dotnet_Eticaret.Areas.Admin.Models;
using dotnet_Eticaret.Areas.Admin.Models.Account;
using dotnet_Eticaret.Areas.Admin.Models.Coupon;
using dotnet_Eticaret.Areas.Admin.Models.Product;
using Microsoft.EntityFrameworkCore;

namespace dotnet_Eticaret.Models;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options){}

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<File> Files { get; set; }
    public DbSet<ProductFile> ProductFiles { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderStatu> OrderStatus { get; set; }
    public DbSet<OrderStatuHistory> OrderStatuHistories { get; set; }
    public DbSet<WalletTransaction> WalletTransactions { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<CouponRule> CouponRules { get; set; }
    public DbSet<CouponType> CouponTypes { get; set; }
    public DbSet<CouponUsage> CouponUsages { get; set; }
    public DbSet<CheckoutCardInformation> CheckoutCardInformation { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Primary Key
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<ProductFile>().HasKey(pf => new { pf.ProductId, pf.FileId });
        modelBuilder.Entity<Cart>().HasKey(up => new { up.UserId, up.ProductId });
        modelBuilder.Entity<Favorite>().HasKey(up => new { up.UserId, up.ProductId });
        modelBuilder.Entity<OrderItem>().HasKey(op => new { op.OrderId, op.ProductId });
        modelBuilder.Entity<OrderStatuHistory>().HasKey(oo => new { oo.OrderId, oo.OrderStatuId });
        modelBuilder.Entity<CouponRule>().HasKey(ct => new { ct.CouponId, ct.CouponTypeId, ct.TargetId });
        modelBuilder.Entity<CheckoutCardInformation>().HasKey(cci => cci.OrderId);

        // Current Filter
        modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Cart>().HasQueryFilter(c => !c.Product!.IsDeleted);
        modelBuilder.Entity<Favorite>().HasQueryFilter(f => !f.Product!.IsDeleted);
        modelBuilder.Entity<ProductFile>().HasQueryFilter(pf => !pf.Product!.IsDeleted);
        modelBuilder.Entity<UserRole>().HasQueryFilter(ur => !ur.User.IsDeleted);
        modelBuilder.Entity<Coupon>().HasQueryFilter(c => !c.IsDeleted);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .IsRequired(false);
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .IsRequired(false);
        modelBuilder.Entity<WalletTransaction>()
            .HasOne(w => w.User)
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .IsRequired(false);
        modelBuilder.Entity<WalletTransaction>()
            .HasOne(w => w.Order)
            .WithMany()
            .HasForeignKey(w => w.OrderId)
            .IsRequired(false);
        modelBuilder.Entity<Coupon>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .IsRequired(false);
        modelBuilder.Entity<CouponRule>()
            .HasOne(c => c.Coupon)
            .WithMany()
            .HasForeignKey(c => c.CouponId)
            .IsRequired(false);
        modelBuilder.Entity<Product>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.SellerId)
            .IsRequired(false);
        modelBuilder.Entity<CheckoutCardInformation>()
            .HasOne(p => p.Order)
            .WithMany()
            .HasForeignKey(p => p.OrderId)
            .IsRequired(false);

        modelBuilder.Entity<CouponUsage>(cu =>
        {
            cu.HasOne(c => c.Coupon)
                .WithMany()
                .HasForeignKey(c => c.CouponId)
                .IsRequired(false);

            cu.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .IsRequired(false);

            cu.HasOne(c => c.Order)
                .WithMany()
                .HasForeignKey(c => c.OrderId)
                .IsRequired(false);
        });

        // SqlServer İçin
        modelBuilder.Entity<OrderStatuHistory>()
            .HasOne(osh => osh.OrderStatu)
            .WithMany()
            .HasForeignKey(osh => osh.OrderStatuId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>().Property(u => u.Wallet).HasPrecision(18, 2);
        modelBuilder.Entity<WalletTransaction>().Property(w => w.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<CouponUsage>().Property(cu => cu.DiscountAmount).HasPrecision(18, 2);

        // Seed Data
        modelBuilder.Entity<Coupon>().HasData(
                // 1. Herkese Açık - Yüzdelik İndirim (Şartsız & Sınırsız & Tekrar Kullanılabilir)
                new Coupon
                {
                    Id = 1,
                    Name = "Hoşgeldin %10 İndirimi",
                    Code = "HERKESE10",
                    DiscountType = "Percentage",
                    DiscountValue = 10,
                    MinimumOrderAmount = 0,
                    Quantity = null, // Sınırsız
                    Reuse = true,    // Her müşteri defalarca kullanabilir
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 2. Herkese Açık - Sabit TL İndirimi + Minimum Sepet Şartı (Tek Kullanımlık)
                new Coupon
                {
                    Id = 2,
                    Name = "500 TL Üzeri 100 TL İndirim",
                    Code = "SEPET100",
                    DiscountType = "Fixed",
                    DiscountValue = 100,
                    MinimumOrderAmount = 500, // Alt limit 500 TL
                    Quantity = 500,
                    Reuse = false,            // Müşteri başına sadece 1 defa
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 2, 11, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = false
                },

                // 3. Kategori Kuralı: Sadece "Elektronik" (Kategori Id: 1) Ürünlerinde Geçerli
                new Coupon
                {
                    Id = 3,
                    Name = "Elektronik Ürünlerinde %15 Fırsatı",
                    Code = "ELEKTRONIK15",
                    DiscountType = "Percentage",
                    DiscountValue = 15,
                    MinimumOrderAmount = 0,
                    Quantity = 200,
                    Reuse = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 4. Satıcı Kuralı: Sadece "seller1" (Satıcı Id: 2) Mağazasında Geçerli
                new Coupon
                {
                    Id = 4,
                    Name = "Seller1 Mağazasına Özel 150 TL İndirim",
                    Code = "SELLER1OZEL",
                    DiscountType = "Fixed",
                    DiscountValue = 150,
                    MinimumOrderAmount = 300,
                    Quantity = 100,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 4, 13, 0, 0, DateTimeKind.Utc),
                    UserId = 2, // Satıcının kendi kuponu
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = false
                },

                // 5. Ürün Kuralı: Sadece "Kablosuz Kulaklık" (Ürün Id: 1) İçin Geçerli
                new Coupon
                {
                    Id = 5,
                    Name = "Kablosuz Kulaklıkta Net 50 TL İndirim",
                    Code = "KULAKLIK50",
                    DiscountType = "Fixed",
                    DiscountValue = 50,
                    MinimumOrderAmount = 0,
                    Quantity = 50,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 5, 14, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 6. Kişiye Özel: Sadece "customer1" (Kullanıcı Id: 4) İçin Tanımlı
                // (Customer1 Kuponlarım sayfasında GÖRÜR, Customer2 GÖREMEZ)
                new Coupon
                {
                    Id = 6,
                    Name = "Customer1'e Özel VIP %20 İndirim",
                    Code = "CUSTOMER1OZEL",
                    DiscountType = "Percentage",
                    DiscountValue = 20,
                    MinimumOrderAmount = 250,
                    Quantity = 1,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 6, 15, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 7. Kişiye Özel: Sadece "customer2" (Kullanıcı Id: 5) İçin Tanımlı
                // (Customer1 Kuponlarım sayfasında ASLA GÖREMEZ)
                new Coupon
                {
                    Id = 7,
                    Name = "Customer2'ye Özel 200 TL Hediye",
                    Code = "CUSTOMER2OZEL",
                    DiscountType = "Fixed",
                    DiscountValue = 200,
                    MinimumOrderAmount = 500,
                    Quantity = 1,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 7, 16, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = false
                },

                // 8. Kullanılmış Kupon (Customer1 bunu kullandı, Reuse = false -> "Kullanılanlar" sekmesinde görünür)
                new Coupon
                {
                    Id = 8,
                    Name = "Tek Seferlik 75 TL Alışveriş Kuponu",
                    Code = "KULLANILDI75",
                    DiscountType = "Fixed",
                    DiscountValue = 75,
                    MinimumOrderAmount = 150,
                    Quantity = 100,
                    Reuse = false, // Tek kullanımlık
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 8, 17, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = false
                },

                // 9. Kullanılmış Ama Tekrar Kullanılabilen Kupon (Customer1 kullandı, Reuse = true -> "Aktifler"de kalır)
                new Coupon
                {
                    Id = 9,
                    Name = "Sürekli Geçerli %5 Sadakat İndirimi",
                    Code = "SADAKAT5",
                    DiscountType = "Percentage",
                    DiscountValue = 5,
                    MinimumOrderAmount = 0,
                    Quantity = null,
                    Reuse = true, // Tekrar tekrar kullanılabilir
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 9, 18, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 10. Süresi Dolmuş Kupon (Tarih Geçmiş -> "Süresi Dolanlar" sekmesinde görünür)
                new Coupon
                {
                    Id = 10,
                    Name = "Ekim Ayı Geçmiş Kampanya",
                    Code = "GECMIS50",
                    DiscountType = "Fixed",
                    DiscountValue = 50,
                    MinimumOrderAmount = 0,
                    Quantity = 500,
                    Reuse = true,
                    StartDate = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc), // Geçmişte kaldı
                    CreatedAt = new DateTime(2026, 10, 1, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 11. Henüz Başlamamış Kupon (Gelecek Tarihli -> Sepette "Henüz başlamadı" uyarısı verir)
                new Coupon
                {
                    Id = 11,
                    Name = "Yılbaşı 2027 Erken Kuponu",
                    Code = "YILBASI2027",
                    DiscountType = "Percentage",
                    DiscountValue = 30,
                    MinimumOrderAmount = 1000,
                    Quantity = 100,
                    Reuse = false,
                    StartDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc), // Gelecek tarih
                    EndDate = new DateTime(2027, 1, 5, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 12. Kotası / Kullanım Limiti Tükenmiş Kupon (Quantity = 0 -> Sepette "Kupon tükendi" uyarısı verir)
                new Coupon
                {
                    Id = 12,
                    Name = "Sınırlı Kontenjan Kuponu (Tükendi)",
                    Code = "TUKENDI100",
                    DiscountType = "Fixed",
                    DiscountValue = 100,
                    MinimumOrderAmount = 200,
                    Quantity = 0, // Adet bitti
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 11, 11, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 13. Pasife Alınmış Kupon (IsActive = false -> Listede pasif, sepette uygulanamaz)
                new Coupon
                {
                    Id = 13,
                    Name = "İptal Edilen / Pasif Kampanya",
                    Code = "PASIFKOD",
                    DiscountType = "Percentage",
                    DiscountValue = 50,
                    MinimumOrderAmount = 0,
                    Quantity = 10,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = false, // Yönetici pasif yaptı
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 14. Çoklu Kural Kombinasyonu: Hem "Elektronik" (Kategori: 1) HEM "seller1" (Satıcı: 2) Ürünü Olmalı
                new Coupon
                {
                    Id = 14,
                    Name = "Seller1 Elektronik Ürünlerinde %25 İndirim",
                    Code = "SUPERKOMBO",
                    DiscountType = "Percentage",
                    DiscountValue = 25,
                    MinimumOrderAmount = 1000,
                    Quantity = 50,
                    Reuse = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 13, 13, 0, 0, DateTimeKind.Utc),
                    UserId = 2,
                    IsActive = true,
                    IsDeleted = false,
                    IsCombinable = true
                },

                // 15. Genel sepet indirimi — birlikte kullanılabilir
                new Coupon
                {
                    Id = 15,
                    Name = "Birleşebilir Sepet 50 TL",
                    Code = "BIRLIKTE50",
                    DiscountType = "Fixed",
                    DiscountValue = 50,
                    MinimumOrderAmount = 250,
                    Quantity = 500,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 14, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 16. Genel sepet indirimi — başka kuponla kullanılamaz
                new Coupon
                {
                    Id = 16,
                    Name = "Birleşemez Sepet 75 TL",
                    Code = "TEKSEPET75",
                    DiscountType = "Fixed",
                    DiscountValue = 75,
                    MinimumOrderAmount = 300,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 14, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 17. Kategori 1 için sabit indirim, birleşebilir
                new Coupon
                {
                    Id = 17,
                    Name = "Elektronik 100 TL Ek İndirim",
                    Code = "EKATEGORI100",
                    DiscountType = "Fixed",
                    DiscountValue = 100,
                    MinimumOrderAmount = 500,
                    Quantity = 300,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 18. Kategori 1 için tek başına uygulanır
                new Coupon
                {
                    Id = 18,
                    Name = "Elektronik 60 TL Tekli İndirim",
                    Code = "ELEKTRONIK60",
                    DiscountType = "Fixed",
                    DiscountValue = 60,
                    MinimumOrderAmount = 0,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 19. Satıcı 2, birleşebilir yüzde
                new Coupon
                {
                    Id = 19,
                    Name = "Seller1 Yüzde 5 Ek İndirim",
                    Code = "SATICIEK5",
                    DiscountType = "Percentage",
                    DiscountValue = 5,
                    MinimumOrderAmount = 200,
                    Quantity = null,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 16, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 2,
                    IsActive = true,
                    IsDeleted = false
                },

                // 20. Satıcı 2, birleşemez sabit
                new Coupon
                {
                    Id = 20,
                    Name = "Seller1 90 TL Tekli İndirim",
                    Code = "SATICITEK90",
                    DiscountType = "Fixed",
                    DiscountValue = 90,
                    MinimumOrderAmount = 250,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 2,
                    IsActive = true,
                    IsDeleted = false
                },

                // 21. Ürün 1, birleşebilir yüzde
                new Coupon
                {
                    Id = 21,
                    Name = "Kulaklık Yüzde 10 Ek İndirim",
                    Code = "URUNEK10",
                    DiscountType = "Percentage",
                    DiscountValue = 10,
                    MinimumOrderAmount = 0,
                    Quantity = null,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 17, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 22. Ürün 1, birleşemez sabit
                new Coupon
                {
                    Id = 22,
                    Name = "Kulaklık 200 TL Tekli İndirim",
                    Code = "URUNTEK200",
                    DiscountType = "Fixed",
                    DiscountValue = 200,
                    MinimumOrderAmount = 0,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 17, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 23. Yalnızca kullanıcı 4, birleşebilir
                new Coupon
                {
                    Id = 23,
                    Name = "Customer1 50 TL Ek Kupon",
                    Code = "VIPBIRLES50",
                    DiscountType = "Fixed",
                    DiscountValue = 50,
                    MinimumOrderAmount = 100,
                    Quantity = 50,
                    Reuse = false,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 18, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 24. Yalnızca kullanıcı 4, birleşemez
                new Coupon
                {
                    Id = 24,
                    Name = "Customer1 100 TL Tekli Kupon",
                    Code = "VIPTEK100",
                    DiscountType = "Fixed",
                    DiscountValue = 100,
                    MinimumOrderAmount = 100,
                    Quantity = 50,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 18, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 25. EndDate null, MinimumOrderAmount null, Quantity null
                new Coupon
                {
                    Id = 25,
                    Name = "Süresiz Yüzde 3 Ek İndirim",
                    Code = "SURESIZ3",
                    DiscountType = "Percentage",
                    DiscountValue = 3,
                    MinimumOrderAmount = null,
                    Quantity = null,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = null,
                    CreatedAt = new DateTime(2026, 11, 19, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 26. İndirim uygun toplamı aşmamalı testi
                new Coupon
                {
                    Id = 26,
                    Name = "Sepet Tutarını Aşan 2000 TL İndirim",
                    Code = "SINIRTEST2000",
                    DiscountType = "Fixed",
                    DiscountValue = 2000,
                    MinimumOrderAmount = 100,
                    Quantity = 50,
                    Reuse = false,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 19, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 27. Üst sınır yüzde 100 testi
                new Coupon
                {
                    Id = 27,
                    Name = "Yüzde 100 Tekli İndirim",
                    Code = "TAM100",
                    DiscountType = "Percentage",
                    DiscountValue = 100,
                    MinimumOrderAmount = 0,
                    Quantity = 20,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 28. Alt limite tam eşit ve altı durumları testi
                new Coupon
                {
                    Id = 28,
                    Name = "1000 TL Alt Limit Ek Kupon",
                    Code = "ESIK1000",
                    DiscountType = "Fixed",
                    DiscountValue = 100,
                    MinimumOrderAmount = 1000,
                    Quantity = 15,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 29. Birleşebilir ama pasif — uygulanmamalı
                new Coupon
                {
                    Id = 29,
                    Name = "Pasif Birleşebilir Kampanya",
                    Code = "PASIFEK20",
                    DiscountType = "Percentage",
                    DiscountValue = 20,
                    MinimumOrderAmount = 0,
                    Quantity = 10,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = false,
                    IsDeleted = false
                },

                // 30. Birleşebilir ama silinmiş — uygulanmamalı
                new Coupon
                {
                    Id = 30,
                    Name = "Silinmiş Birleşebilir Kampanya",
                    Code = "SILINMIS75",
                    DiscountType = "Fixed",
                    DiscountValue = 75,
                    MinimumOrderAmount = 150,
                    Quantity = 10,
                    Reuse = false,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = true
                },

                // 31. Kategori 1 VE Satıcı 2; birleşemez
                new Coupon
                {
                    Id = 31,
                    Name = "Seller1 Elektronik Tekli Kampanya",
                    Code = "TEKKOMBO15",
                    DiscountType = "Percentage",
                    DiscountValue = 15,
                    MinimumOrderAmount = 150,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 22, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 2,
                    IsActive = true,
                    IsDeleted = false
                },

                // 32. Kullanıcı 4 VE Kategori 1; birleşebilir
                new Coupon
                {
                    Id = 32,
                    Name = "Customer1 Elektronik Ek İndirimi",
                    Code = "VIPKATEGORI15",
                    DiscountType = "Percentage",
                    DiscountValue = 15,
                    MinimumOrderAmount = 400,
                    Quantity = 100,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 33. Kullanıcı 4 VE Ürün 1; birleşemez
                new Coupon
                {
                    Id = 33,
                    Name = "Customer1 Kulaklık Tekli İndirimi",
                    Code = "VIPURUN75",
                    DiscountType = "Fixed",
                    DiscountValue = 75,
                    MinimumOrderAmount = 250,
                    Quantity = 100,
                    Reuse = false,
                    IsCombinable = false,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 34. Satıcı 2 VE Ürün 1; birleşebilir
                new Coupon
                {
                    Id = 34,
                    Name = "Seller1 Kulaklık Ek İndirimi",
                    Code = "SATICIURUN15",
                    DiscountType = "Percentage",
                    DiscountValue = 15,
                    MinimumOrderAmount = 0,
                    Quantity = 100,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 2,
                    IsActive = true,
                    IsDeleted = false
                },

                // 35. Quantity null, Reuse false, IsCombinable true
                new Coupon
                {
                    Id = 35,
                    Name = "Sınırsız Adetli Tek Kullanım Ek Kuponu",
                    Code = "SINIRSIZTEK",
                    DiscountType = "Fixed",
                    DiscountValue = 60,
                    MinimumOrderAmount = 0,
                    Quantity = null,
                    Reuse = false,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 24, 9, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                },

                // 36. Kategori 1, Quantity 0, birleşebilir ama uygulanmamalı
                new Coupon
                {
                    Id = 36,
                    Name = "Elektronik Kotası Biten Ek Kupon",
                    Code = "KATEGORIBITTI",
                    DiscountType = "Fixed",
                    DiscountValue = 30,
                    MinimumOrderAmount = 0,
                    Quantity = 0,
                    Reuse = true,
                    IsCombinable = true,
                    StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                    CreatedAt = new DateTime(2026, 11, 24, 10, 0, 0, DateTimeKind.Utc),
                    UserId = 1,
                    IsActive = true,
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<CouponRule>().HasData(
                // Kupon 3 -> Kategori Kuralı (1: Kategori, TargetId: 1 = Elektronik)
                new CouponRule { CouponId = 3, CouponTypeId = 1, TargetId = 1 },

                // Kupon 4 -> Satıcı Kuralı (2: Satıcı, TargetId: 2 = seller1)
                new CouponRule { CouponId = 4, CouponTypeId = 2, TargetId = 2 },

                // Kupon 5 -> Ürün Kuralı (4: Ürün, TargetId: 1 = Kablosuz Kulaklık)
                new CouponRule { CouponId = 5, CouponTypeId = 4, TargetId = 1 },

                // Kupon 6 -> Kullanıcı Kuralı (3: Kullanıcı, TargetId: 4 = customer1)
                new CouponRule { CouponId = 6, CouponTypeId = 3, TargetId = 4 },

                // Kupon 7 -> Kullanıcı Kuralı (3: Kullanıcı, TargetId: 5 = customer2)
                new CouponRule { CouponId = 7, CouponTypeId = 3, TargetId = 5 },

                // Kupon 14 -> Çoklu Kural (Hem Kategori: 1, Hem Satıcı: 2)
                new CouponRule { CouponId = 14, CouponTypeId = 1, TargetId = 1 },
                new CouponRule { CouponId = 14, CouponTypeId = 2, TargetId = 2 },

                // Yeni kuponların hedef kuralları — 1: Kategori, 2: Satıcı, 3: Kullanıcı, 4: Ürün
                new CouponRule { CouponId = 17, CouponTypeId = 1, TargetId = 1 },
                new CouponRule { CouponId = 18, CouponTypeId = 1, TargetId = 1 },
                new CouponRule { CouponId = 19, CouponTypeId = 2, TargetId = 2 },
                new CouponRule { CouponId = 20, CouponTypeId = 2, TargetId = 2 },
                new CouponRule { CouponId = 21, CouponTypeId = 4, TargetId = 1 },
                new CouponRule { CouponId = 22, CouponTypeId = 4, TargetId = 1 },
                new CouponRule { CouponId = 23, CouponTypeId = 3, TargetId = 4 },
                new CouponRule { CouponId = 24, CouponTypeId = 3, TargetId = 4 },
                new CouponRule { CouponId = 31, CouponTypeId = 1, TargetId = 1 },
                new CouponRule { CouponId = 31, CouponTypeId = 2, TargetId = 2 },
                new CouponRule { CouponId = 32, CouponTypeId = 3, TargetId = 4 },
                new CouponRule { CouponId = 32, CouponTypeId = 1, TargetId = 1 },
                new CouponRule { CouponId = 33, CouponTypeId = 3, TargetId = 4 },
                new CouponRule { CouponId = 33, CouponTypeId = 4, TargetId = 1 },
                new CouponRule { CouponId = 34, CouponTypeId = 2, TargetId = 2 },
                new CouponRule { CouponId = 34, CouponTypeId = 4, TargetId = 1 },
                new CouponRule { CouponId = 36, CouponTypeId = 1, TargetId = 1 }
            );

            modelBuilder.Entity<CouponUsage>().HasData(
                // customer1 (Id: 4), Kupon 8'i (KULLANILDI75) daha önce kullanmış (Tek kullanımlık olduğu için Kuponlarım'da "Kullanılanlar" sekmesine düşer)
                new CouponUsage
                {
                    Id = 1,
                    CouponId = 8,
                    UserId = 4,
                    OrderId = null,
                    DiscountAmount = 75,
                    CreatedAt = new DateTime(2026, 11, 15, 14, 30, 0, DateTimeKind.Utc)
                },

                // customer1 (Id: 4), Kupon 9'u (SADAKAT5) daha önce kullanmış (Tekrar kullanılabilir olduğu için halen "Aktifler"de kalır)
                new CouponUsage
                {
                    Id = 2,
                    CouponId = 9,
                    UserId = 4,
                    OrderId = null,
                    DiscountAmount = 45,
                    CreatedAt = new DateTime(2026, 11, 16, 16, 0, 0, DateTimeKind.Utc)
                },

                // 3. Tekrar kullanılabilir kupon ikinci kez kullanılmış — Reuse=true davranışı
                new CouponUsage
                {
                    Id = 3, CouponId = 9, UserId = 4, OrderId = null, DiscountAmount = 25,
                    CreatedAt = new DateTime(2026, 11, 17, 11, 0, 0, DateTimeKind.Utc)
                },

                // 4. Customer2, kupon 2'yi kullanmış; customer1 halen kullanabilir
                new CouponUsage
                {
                    Id = 4, CouponId = 2, UserId = 5, OrderId = null, DiscountAmount = 100,
                    CreatedAt = new DateTime(2026, 11, 18, 11, 0, 0, DateTimeKind.Utc)
                },

                // 5. Sınırsız stoklu ama müşteri başına tek kullanımlık kupon
                new CouponUsage
                {
                    Id = 5, CouponId = 35, UserId = 4, OrderId = null, DiscountAmount = 60,
                    CreatedAt = new DateTime(2026, 11, 19, 11, 0, 0, DateTimeKind.Utc)
                }
            );

        modelBuilder.Entity<CouponType>().HasData(
            new CouponType
            {
                Id = 1,
                Name = "Kategori",

            },   
            new CouponType
            {
                Id = 2,
                Name = "Satıcı",
            },
            new CouponType
            {
                Id = 3,
                Name = "Kullanıcı",
            },
            new CouponType
            {
                Id = 4,
                Name = "Ürün",
        });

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

        modelBuilder.Entity<PaymentMethod>().HasData(
            new PaymentMethod
            {
                Id = 1,
                Name = "Kredi/Banka Kartı",
            },
            new PaymentMethod
            {
                Id = 2,
                Name = "Kapıda Ödeme",
            },
            new PaymentMethod
            {
                Id = 3,
                Name = "Bakiye Kullanımı",
            },
            new PaymentMethod
            {
                Id = 4,
                Name = "Kupon Kullanımı",
            },
            new PaymentMethod
            {
                Id = 5,
                Name = "Bakiye ve kupon Kullanımı",
            }
        );

        modelBuilder.Entity<OrderStatuHistory>().HasData(
            new OrderStatuHistory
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
        
        modelBuilder.Entity<OrderStatu>().HasData(
            new OrderStatu
            {
                Id = 1,
                Name = "Sipariş Alındı",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <rect x="3" y="3" width="18" height="18" rx="2"/>
                    <path d="m9 12 2 2 4-4"/>
                </svg>
                """
            },
            new OrderStatu
            {
                Id = 2,
                Name = "Hazırlanıyor",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <path d="M21 8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16Z"/>
                    <path d="m3.3 7 8.7 5 8.7-5"/>
                    <path d="M12 22V12"/>
                </svg>
                """
            },
            new OrderStatu
            {
                Id = 3,
                Name = "Kargoya Hazır",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <path d="M10 17h4V5H2v12h3"/>
                    <path d="M14 9h4l4 4v4h-3"/>
                    <circle cx="7.5" cy="17.5" r="2.5"/>
                    <circle cx="16.5" cy="17.5" r="2.5"/>
                </svg>
                """
            },
            new OrderStatu
            {
                Id = 4,
                Name = "Kargo Alındı",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <path d="M10 17h4V5H2v12h3"/>
                    <path d="M14 9h4l4 4v4h-3"/>
                    <circle cx="7.5" cy="17.5" r="2.5"/>
                    <circle cx="16.5" cy="17.5" r="2.5"/>
                </svg>
                """
            },
            new OrderStatu
            {
                Id = 5,
                Name = "Teslim Edildi",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="10"/>
                    <path d="m8 12 3 3 5-6"/>
                </svg>
                """
            },
            new OrderStatu
            {
                Id = 6,
                Name = "İptal Edildi",
                Image = """
                <svg width="20" height="20" viewBox="0 0 24 24"
                    fill="none" stroke="currentColor" stroke-width="2"
                    stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="12" cy="12" r="10"/>
                    <path d="m15 9-6 6"/>
                    <path d="m9 9 6 6"/>
                </svg>
                """
            }
        );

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
        
        modelBuilder.Entity<Cart>().HasData(
            new Cart
            {
                Id = 1,
                UserId = 1,
                ProductId = 3,
                Quantity = 3,
                CreatedAt = new DateTime(2026, 11, 5, 0, 0, 0, DateTimeKind.Utc)            
            },
            new Cart
            {
                Id = 2,
                UserId = 1,
                ProductId = 4,
                Quantity = 1,
                CreatedAt = new DateTime(2026, 11, 5, 0, 0, 0, DateTimeKind.Utc)
            });
        
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "admin",
                Email = "admin@admin.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("admin145"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 2,
                Name = "seller1",
                Email = "seller1@seller1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("seller1"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 3,
                Name = "seller2",
                Email = "seller2@seller2.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("seller2"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 4,
                Name = "customer1",
                Email = "customer1@customer1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("customer1"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 5,
                Name = "customer2",
                Email = "customer2@custmer2.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("customer2"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
            },
            new User
            {
                Id = 6,
                Name = "courier1",
                Email = "courier1@courier1.com",
                Password = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("courier1"))),
                IsEmailConfirmed = true,
                HasReceivedWelcomeEmail = true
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
