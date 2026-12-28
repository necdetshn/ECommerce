using ECommerce.DataAccess.Interfaces.Repositories;

namespace ECommerce.Business.Services;

public abstract class BaseService
{
    protected readonly IUnitOfWork _unitOfWork;

    protected BaseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
}