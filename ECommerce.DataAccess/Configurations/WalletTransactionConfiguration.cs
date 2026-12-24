using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransactionEntity>
{
    public void Configure(EntityTypeBuilder<WalletTransactionEntity> builder)
    {
        // Indexes
        builder.HasIndex(w => new { w.UserId, w.CreatedAt });

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_WalletTransactions_Amount", "[Amount] <> 0");
    }
}
