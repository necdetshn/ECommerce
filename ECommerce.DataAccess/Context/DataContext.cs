using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Context;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options){}

    public DbSet<CartEntity> Carts { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<CategoryHistoryEntity> CategoryHistory { get; set; }
    public DbSet<CouponEntity> Coupons { get; set; }
    public DbSet<CouponHistoryEntity> CouponHistories { get; set; }
    public DbSet<CouponRuleEntity> CouponRules { get; set; }
    public DbSet<CouponUsageEntity> CouponUsages { get; set; }
    public DbSet<FavoriteEntity> Favorites { get; set; }
    public DbSet<FileEntity> Files { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderItemEntity> OrderItems { get; set; }
    public DbSet<OrderStatusHistoryEntity> OrderStatusHistories { get; set; }
    public DbSet<ProductEntity> Products { get; set; }
    public DbSet<ProductHistoryEntity> ProductHistories { get; set; }
    public DbSet<ProductImageEntity> ProductImages { get; set; }
    public DbSet<RoleEntity> Roles { get; set; }
    public DbSet<SavedCardEntity> SavedCards { get; set; }
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<UserRoleEntity> UserRoles { get; set; }
    public DbSet<UserTokenEntity> UserTokens { get; set; }
    public DbSet<WalletTransactionEntity> WalletTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);

        // Delete Behavior
        var foreignKeys = modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys());

        foreach (var foreignKey in foreignKeys)
        {
            foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}
