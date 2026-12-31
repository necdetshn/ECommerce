using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Categories;

namespace ECommerce.Business.Mapping;

public static class CategoryMap
{
    public static CategoryEntity ToCreateEntity(this CategoryCreateModel model)
    {
        return new CategoryEntity
        {
            Name = model.Name.Trim(),
            Url = model.Url.Trim().ToLower(),
            ClassName = model.ClassName?.Trim().ToLower()
        };
    }

    public static void ToUpdateEntity(this CategoryCreateModel model, CategoryEntity category)
    {

        category.Name = model.Name.Trim();
        category.Url = model.Url.Trim().ToLower();
        category.ClassName = model.ClassName?.Trim().ToLower();
    }
}