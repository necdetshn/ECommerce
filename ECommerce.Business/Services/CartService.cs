using ECommerce.DataAccess.Interfaces;
using ECommerce.DataAccess.Interfaces.Repositories;

namespace ECommerce.Business.Services;

public class CartService : BaseService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUserService;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _currentUserService = currentUserService;
    }


}