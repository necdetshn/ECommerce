using ECommerce.Business.Results;
using ECommerce.Business.Validators;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Products;

namespace ECommerce.Business.Services;

public class ProductService : BaseService<ProductRepository>
{
    private readonly IRepository<CategoryEntity> _categoryRepository;

    public ProductService(
        ProductRepository repository, 
        IUnitOfWork unitOfWork, 
        IRepository<CategoryEntity> categoryRepository) 
        : base(repository, unitOfWork)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<IReadOnlyList<ProductListModel>> GetActiveProductsAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetProductListAsync(p => p.IsActive, cancellationToken);
    }
    public async Task<Result<Guid>> CreateAsync(ProductCreateModel model, CancellationToken cancellationToken = default)
    {
        var validation = ModelValidator.Validate(model);

        if (!validation.IsSuccess)
            return Result<Guid>.Failure(validation.Message);
        

        bool isNameExists = await _repository.AnyAsync(p => p.Name == model.Name, cancellationToken);

        if (isNameExists)
            return Result<Guid>.Failure("Bu ürün adı zaten kullanılıyor.");

        bool isUrlExists = await _repository.AnyAsync(p => p.Url == model.Url, cancellationToken);

        if (isUrlExists)
            return Result<Guid>.Failure("Bu ürün URL'si zaten kullanılıyor.");

        bool isCategoryExists = await _categoryRepository.AnyAsync(c => c.Id == model.CategoryId, cancellationToken);
        if (!isCategoryExists)
            return Result<Guid>.Failure("Kategori bulunamadı.");

        throw new NotImplementedException();
    }
}