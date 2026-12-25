using ECommerce.DataAccess.Interfaces.Repositories;

namespace ECommerce.Business.Services;

public abstract class BaseService<TRepository>
    where TRepository : class
{
    protected readonly TRepository _repository;
    protected readonly IUnitOfWork _unitOfWork;

    protected BaseService(TRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
}
