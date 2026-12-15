using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebUI.ViewComponents;

public class Category : ViewComponent
{
    private readonly DataContext _context;
        public Category(DataContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            return View(_context.Categories.Where(x=> x.SellerId==null).ToList());
        }
}