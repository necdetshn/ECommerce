using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class SavedCardConfiguration : IEntityTypeConfiguration<SavedCardEntity>
{
    public void Configure(EntityTypeBuilder<SavedCardEntity> builder)
    {
        builder.ToTable("SavedCard");
        builder.HasKey(c => new { c.CardNumber });
    }
}
