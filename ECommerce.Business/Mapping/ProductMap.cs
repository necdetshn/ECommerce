using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Products;

namespace ECommerce.Business.Mapping;

public static class ProductMap
{
    public static ProductEntity ToCreateEntity(this ProductCreateModel model)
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
        };
    }

    public static void ToUpdateEntity(this ProductEditModel model, ProductEntity product)
    {
        product.Name = model.Name.Trim();
        product.Url = model.Url.Trim().ToLower();
        product.Price = model.Price;
        product.Stock = model.Stock;
        product.Description = model.Description;
        product.IsActive = model.IsActive;
        product.IsOnHomePage = model.IsOnHomePage;
        product.IsOpportunity = model.IsOpportunity;
        product.CategoryId = model.CategoryId;
    }
}