using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Products;

namespace ECommerce.Business.Mapping;

public static class ProductMap
{
    public static ProductEntity ToEntity(this ProductCreateModel model)
    {
        return new ProductEntity
        {
            Name = model.Name.Trim(),
            Url = model.Url.Trim().ToLower(),
            Price = model.Price,
            Stock = model.Stock,
            Description = model.Description,
            IsActive = model.IsActive,
            IsOnHomePage = model.IsOnHomePage,
            IsOpportunity = model.IsOpportunity,
            SellerId = model.SellerId,
            CategoryId = model.CategoryId,
            CoverImageId = model.CoverImageId,
        };
    }
}