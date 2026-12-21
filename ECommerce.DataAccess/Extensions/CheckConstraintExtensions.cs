using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Extensions;

public static class CheckConstraintExtensions
{
    public static void ConfigureCheckConstraint<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        string name,
        string sql)
        where TEntity : class
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(name, sql);
        });
    }
}