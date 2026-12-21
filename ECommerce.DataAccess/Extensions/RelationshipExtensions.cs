using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Extensions;

public static class RelationshipExtensions
{
    // Reference
    public static void ConfigureReference<TDependent, TPrincipal>(
        this EntityTypeBuilder<TDependent> builder,
        Expression<Func<TDependent, TPrincipal?>> navigation,
        Expression<Func<TDependent, object?>> foreignKey)
        where TDependent : class
        where TPrincipal : class
    {
        builder.HasOne(navigation)
            .WithMany()
            .HasForeignKey(foreignKey)
            .OnDelete(DeleteBehavior.NoAction);
    }

    // Collection
    public static void ConfigureCollection<TPrincipal, TDependent>(
        this EntityTypeBuilder<TPrincipal> builder,
        Expression<Func<TPrincipal, IEnumerable<TDependent>?>> collection,
        Expression<Func<TDependent, TPrincipal?>> navigation,
        Expression<Func<TDependent, object?>> foreignKey)
        where TPrincipal : class
        where TDependent : class
    {
        builder.HasMany(collection)
            .WithOne(navigation)
            .HasForeignKey(foreignKey)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
