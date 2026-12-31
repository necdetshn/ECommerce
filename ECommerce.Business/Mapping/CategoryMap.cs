using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Categories;

namespace ECommerce.Business.Mapping;

public static class CategoryMap
{
    public static CategoryEntity ToEntity(this CategoryCreateModel model)
    {
        return new CategoryEntity
        {
            Name = model.Name.Trim(),
            Url = model.Url.Trim().ToLower(),
            ClassName = model.ClassName?.Trim().ToLower()
        };
    }
}