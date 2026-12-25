using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Extensions;

public static class SoftDeleteExtensions
{
    internal const string FilterName = "SoftDelete";

    public static void ConfigureSoftDelete<TEntity>(
        this EntityTypeBuilder<TEntity> builder) 
        where TEntity : class, ISoftDelete
    {
        builder.HasQueryFilter(FilterName, q => !q.IsDeleted);

        builder.Property(q => q.IsDeleted)
            .HasDefaultValue(false);
    }
}