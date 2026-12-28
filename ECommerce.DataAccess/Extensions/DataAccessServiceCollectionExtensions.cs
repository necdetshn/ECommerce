using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interceptors;
using ECommerce.DataAccess.Interfaces;
using ECommerce.DataAccess.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.DataAccess.Extensions;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string connectionString)
    {
        // UserId Service
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // DateTime Service
        services.AddSingleton<IDateTimeService, DateTimeService>();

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