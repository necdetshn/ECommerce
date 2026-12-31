using ECommerce.Business.Mapping;
using ECommerce.Business.Results;
using ECommerce.Business.Validators;
using ECommerce.DataAccess.Interfaces;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Models.Categories;
using ECommerce.Entities.Models.Products;

namespace ECommerce.Business.Services;

public class CatalogService : BaseService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;

    public CatalogService(
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService,
        IProductRepository productRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
        _productRepository = productRepository;
        _userRepository = userRepository;
    }

    #region Category

    // Category Get
    public async Task<Result<IReadOnlyList<CategoryListModel>>> GetCategoriesAsync(CancellationToken cancellationToken = default) 
    {
        var categories = await _categoryRepository.GetCategoryListAsync(
            productFilter: p => p.IsActive,
            cancellationToken: cancellationToken);

        return Result<IReadOnlyList<CategoryListModel>>.Success(categories, "Kategoriler başarıyla getirildi.");
    }

    // Category Area Get
    public async Task<Result<IReadOnlyList<CategoryListModel>>> GetAreaCategoriesAsync(CancellationToken cancellationToken = default) 
    {
        var isAdmin = _currentUserService.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase);

        var categories = await _categoryRepository.GetCategoryListAsync(
            c => isAdmin 
                 || c.CreatedByUserId == _currentUserService.UserId 
                 || (c.CreatedByUser != null 
                     && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin")),
            p => isAdmin || p.SellerId == _currentUserService.UserId,
            cancellationToken);

        return Result<IReadOnlyList<CategoryListModel>>.Success(categories, "Kategoriler başarıyla getirildi.");
    }
    
    // Category Create
    public async Task<Result> CategoryCreateAsync(CategoryCreateModel model, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        var category = model.ToEntity();

        var nameExists = await _categoryRepository.AnyAsync(
            c => c.Name == category.Name 
                 && (c.CreatedByUserId == currentUserId 
                     || (c.CreatedByUser != null 
                         && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin"))),
            cancellationToken);

        if (nameExists)
            return Result.Failure("Bu kategori adı kullanımda.");

        var urlExists = await _categoryRepository.AnyAsync(
            c => c.Url == category.Url &&
                 (c.CreatedByUserId == currentUserId ||
                  (c.CreatedByUser != null && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin"))),
            cancellationToken);

        if (urlExists)
            return Result.Failure("Bu URL kullanımda.");

        _categoryRepository.Add(category);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Kategori başarıyla oluşturuldu.");
    }

    // Category Edit
    public async Task<Result> CategoryEditAsync(CategoryEditModel model, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");
        
        var isAdmin = _currentUserService.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase);

        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        if (model.Id == Guid.Empty)
            return Result.Failure("Geçersiz kategori.");

        var category = await _categoryRepository.GetAsync(
            c => c.Id == model.Id 
                 && (c.CreatedByUserId == currentUserId || isAdmin),
            cancellationToken);
        if (category == null)
            return Result.Failure("Kategori bulunamadı.");

        var changes = model.ToEntity();

        var nameExists = await _categoryRepository.AnyAsync(
            c => c.Id != category.Id &&
                 c.Name == changes.Name &&
                 (c.CreatedByUserId == category.CreatedByUserId ||
                  (c.CreatedByUser != null && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin"))),
            cancellationToken);

        if (nameExists)
            return Result.Failure("Bu kategori adı kullanımda.");

        var urlExists = await _categoryRepository.AnyAsync(
            c => c.Id != category.Id &&
                 c.Url == changes.Url &&
                 (c.CreatedByUserId == category.CreatedByUserId ||
                  (c.CreatedByUser != null && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin"))),
            cancellationToken);

        if (urlExists)
            return Result.Failure("Bu URL kullanımda.");

        category.Name = changes.Name;
        category.Url = changes.Url;
        category.ClassName = changes.ClassName;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Kategori başarıyla güncellendi.");
    }

    // Category Delete
    public async Task<Result> CategoryDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Result.Failure("Geçersiz kategori.");

        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var isAdmin = _currentUserService.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase);

        var category = await _categoryRepository.GetAsync(
            c => c.Id == id 
                 && (c.CreatedByUserId == currentUserId || isAdmin),
            cancellationToken);

        if (category == null)
            return Result.Failure("Kategori bulunamadı.");

        var hasProducts = await _productRepository.AnyAsync(
            p => p.CategoryId == category.Id,
            cancellationToken);

        if (hasProducts)
            return Result.Failure("Bu kategoriye bağlı ürünler bulunmaktadır.");

        _categoryRepository.Delete(category);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Kategori başarıyla silindi.");
    }

    #endregion 


    #region Product

    // Product Get
    public async Task<Result<IReadOnlyList<ProductListModel>>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetProductListAsync(p => p.IsActive, cancellationToken);

        return Result<IReadOnlyList<ProductListModel>>.Success(products, "Ürünler başarıyla getirildi.");
    }

    // Product Create
    public async Task<Result> ProductCreateAsync(ProductCreateModel model, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");
        
        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        var currentUser = await _userRepository.GetWithRolesAsync(
            u => u.Id == currentUserId, cancellationToken);

        if (currentUser == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var product = model.ToEntity();

        if (currentUser.Roles.Any(r => r.Name.ToLower() == "admin"))
        {
            if (product.SellerId == Guid.Empty)
                return Result.Failure("Lütfen bir satıcı seçin.");

            var sellerExists = await _userRepository.AnyAsync(
                u => u.Id == product.SellerId && u.Roles.Any(r => r.Name == "Seller"),
                cancellationToken);

            if (!sellerExists)
                return Result.Failure("Geçersiz satıcı seçimi.");
        }
        else
        {
            if (!currentUser.Roles.Any(r => r.Name.ToLower() == "seller"))
                return Result.Failure("Ürün ekleme yetkiniz yok.");

            if (product.SellerId != Guid.Empty && product.SellerId != currentUser.Id)
                return Result.Failure("Başka bir satıcı adına ürün ekleyemezsiniz.");

            product.SellerId = currentUser.Id;
        }

        var urlExists = await _productRepository.AnyAsync(
            p => p.SellerId == product.SellerId && p.Url == product.Url,
            cancellationToken);

        if (urlExists)
            return Result.Failure("Bu URL kullanımda.");

        if (product.CategoryId is Guid categoryId &&
            !await CanUseCategoryAsync(categoryId, product.SellerId, cancellationToken))
            return Result.Failure("Geçersiz kategori seçimi.");

        _productRepository.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Ürün başarıyla oluşturuldu.");
    }

    // Product Edit
    public async Task<Result> ProductEditAsync(ProductEditModel model, CancellationToken cancellationToken = default)
    {
        if (model is null || model.Id == Guid.Empty)
            return Result.Failure("Geçersiz ürün.");

        var validation = ModelValidator.Validate(model);
        if (!validation.IsSuccess)
            return validation;

        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var currentUser = await _userRepository.GetWithRolesAsync(
            u => u.Id == currentUserId, 
            cancellationToken);

        if (currentUser == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        if (currentUser.Roles.Any(r => r.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            || !currentUser.Roles.Any(r => r.Name.Equals("Seller", StringComparison.OrdinalIgnoreCase)))
            return Result.Failure("Ürün düzenleme yetkiniz yok.");

        var product = await _productRepository.GetAsync(
            p => p.Id == model.Id && p.SellerId == currentUser.Id, cancellationToken);

        if (product == null)
            return Result.Failure("Ürün bulunamadı.");

        var url = model.Url.Trim().ToLower();
        var urlExists = await _productRepository.AnyAsync(
            p => p.SellerId == product.SellerId && p.Id != product.Id && p.Url == url,
            cancellationToken);

        if (urlExists)
            return Result.Failure("Bu URL kullanımda.");

        if (model.CategoryId is Guid categoryId &&
            !await CanUseCategoryAsync(categoryId, product.SellerId, cancellationToken))
            return Result.Failure("Geçersiz kategori seçimi.");

        product.Name = model.Name.Trim();
        product.Url = url;
        product.Price = model.Price;
        product.Stock = model.Stock;
        product.Description = model.Description;
        product.IsActive = model.IsActive;
        product.IsOnHomePage = model.IsHome;
        product.IsOpportunity = model.IsOpportunity;
        product.CategoryId = model.CategoryId;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Ürün başarıyla güncellendi.");
    }

    // Product Delete
    public async Task<Result> ProductDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return Result.Failure("Geçersiz ürün.");

        var currentUserId = _currentUserService.UserId;
        if (currentUserId == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var currentUser = await _userRepository.GetWithRolesAsync(
            u => u.Id == currentUserId, cancellationToken);

        if (currentUser == null)
            return Result.Failure("Kullanıcı bulunamadı.");

        var isAdmin = currentUser.Roles.Any(r => r.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase));
        var isSeller = currentUser.Roles.Any(r => r.Name.Equals("Seller", StringComparison.OrdinalIgnoreCase));

        if (!isAdmin && !isSeller)
            return Result.Failure("Ürün silme yetkiniz yok.");

        var product = await _productRepository.GetAsync(
            p => p.Id == id 
                 && (isAdmin || p.SellerId == currentUser.Id), 
            cancellationToken);

        if (product == null)
            return Result.Failure("Ürün bulunamadı.");

        _productRepository.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Ürün başarıyla silindi.");
    }

    // Satıcı kendi kategorilerini ve yöneticilerin ortak kategorilerini kullanabilir.
    private Task<bool> CanUseCategoryAsync(Guid categoryId, Guid sellerId, CancellationToken cancellationToken)
    {
        return _categoryRepository.AnyAsync(
            c => c.Id == categoryId 
                 && (c.CreatedByUserId == sellerId
                    || (c.CreatedByUser != null 
                        && c.CreatedByUser.Roles.Any(r => r.Name.ToLower() == "admin"))),
            cancellationToken);
    }

    #endregion
}
