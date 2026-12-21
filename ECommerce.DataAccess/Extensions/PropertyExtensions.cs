using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Extensions;

public static class PropertyExtensions
{
    // Money
    public static void HasMoneyPrecision<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, decimal>> money)
        where TEntity : class
    {
        builder.Property(money).HasPrecision(18, 2);
    }

    // Null Money (Money Overload)
    public static void HasMoneyPrecision<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, decimal?>> money)
        where TEntity : class
    {
        builder.Property(money).HasPrecision(18, 2);
    }

    // Bool True
    public static void HasDefaultTrue<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, bool>> property)
        where TEntity : class
    {
        builder.Property(property).HasDefaultValue(true);
    }

    // Bool False
    public static void HasDefaultFalse<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, bool>> property)
        where TEntity : class
    {
        builder.Property(property).HasDefaultValue(false);
    }
}