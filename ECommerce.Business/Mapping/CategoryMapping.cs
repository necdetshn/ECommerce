using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Categories;

namespace ECommerce.Business.Mapping;

public static class CategoryMapping
{
    public static CategoryEntity ToEntity(this CategoryCreateModel model)
    {
        var entity = new CategoryEntity();

        model.MapTo(entity);

        return entity;
    }

    public static void MapTo(this CategoryCreateModel model, CategoryEntity entity)
    {
        entity.Name = model.Name;
        entity.Url = model.Url;
        entity.ClassName = model.ClassName;
    }
}