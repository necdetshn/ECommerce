using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfSavedCardRepository : EfRepository<SavedCardEntity>, ISavedCardRepository
{
    public EfSavedCardRepository(DataContext context) : base(context) { }
}
