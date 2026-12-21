using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Extensions;

public static class IndexExtensions
{
    public static void HasUniqueIndex<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, object?>> properties)
        where TEntity : class
    {
        builder.HasIndex(properties).IsUnique();
    }
}
