using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Extensions;

public static class IndexExtensions
{
    public static void HasUniqueIndex<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, object?>> properties)
        where TEntity : class
    {
        builder.HasIndex(properties)
            .IsUnique();
    }

    public static void HasActiveUniqueIndex<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, object?>> properties)
        where TEntity : class, ISoftDelete
    {
        builder.HasIndex(properties)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
