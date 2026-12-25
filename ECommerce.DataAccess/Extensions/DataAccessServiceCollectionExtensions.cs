using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.DataAccess.Extensions;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string connectionString)
    {
        // Interceptors
        services.AddScoped<AuditInterceptor>();
        services.AddScoped<SoftDeleteInterceptor>();

        // Database
        services.AddDbContext<DataContext>((provider, options) =>
        {
            options.UseSqlServer(connectionString);

            var auditInterceptor = provider.GetRequiredService<AuditInterceptor>();

            var softDeleteInterceptor = provider.GetRequiredService<SoftDeleteInterceptor>();

            options.AddInterceptors(auditInterceptor, softDeleteInterceptor);
        });

        // Repositories & Unit of Work
        services.AddRepositories();

        return services;
    }
}