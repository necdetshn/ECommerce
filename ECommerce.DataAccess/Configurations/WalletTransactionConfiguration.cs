using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransactionEntity>
{
    public void Configure(EntityTypeBuilder<WalletTransactionEntity> builder)
    {
        // Relationships
        builder.ConfigureReference(w => w.User, w => w.UserId);
        builder.ConfigureReference(w => w.Order, w => w.OrderId);

        // Properties
        builder.HasMoneyPrecision(w => w.Amount);

        // Indexes
        builder.HasIndex(w => new { w.UserId, w.CreatedAt });

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_WalletTransactions_Amount", "[Amount] <> 0");
    }
}
