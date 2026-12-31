using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.DataAccess.Repositories.EntityFramework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ECommerce.DataAccess.Extensions;

public static class RepositoryServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.TryAddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.TryAddScoped<IUnitOfWork, EfUnitOfWork>();
        services.TryAddScoped<ICartRepository, EfCartRepository>();
        services.TryAddScoped<ICategoryRepository, EfCategoryRepository>();
        services.TryAddScoped<ICouponRepository, EfCouponRepository>();
        services.TryAddScoped<ICouponHistoryRepository, EfCouponHistoryRepository>();
        services.TryAddScoped<ICouponRuleRepository, EfCouponRuleRepository>();
        services.TryAddScoped<ICouponUsageRepository, EfCouponUsageRepository>();
        services.TryAddScoped<IFavoriteRepository, EfFavoriteRepository>();
        services.TryAddScoped<IFileRepository, EfFileRepository>();
        services.TryAddScoped<IOrderRepository, EfOrderRepository>();
        services.TryAddScoped<IOrderItemRepository, EfOrderItemRepository>();
        services.TryAddScoped<IOrderStatusHistoryRepository, EfOrderStatusHistoryRepository>();
        services.TryAddScoped<IProductRepository, EfProductRepository>();
        services.TryAddScoped<IProductHistoryRepository, EfProductHistoryRepository>();
        services.TryAddScoped<IProductImageRepository, EfProductImageRepository>();
        services.TryAddScoped<IRoleRepository, EfRoleRepository>();
        services.TryAddScoped<ISavedCardRepository, EfSavedCardRepository>();
        services.TryAddScoped<IUserRepository, EfUserRepository>();
        services.TryAddScoped<IUserRoleRepository, EfUserRoleRepository>();
        services.TryAddScoped<IUserTokenRepository, EfUserTokenRepository>();
        services.TryAddScoped<IWalletTransactionRepository, EfWalletTransactionRepository>();

        return services;
    }
}
