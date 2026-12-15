using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.WebUI.Controllers;

public class CategoryController : BaseController
{
    public CategoryController(DataContext context) : base(context) { }

    [Route("Category/{url}")]
    public IActionResult Index(string url)
    {
        var products = _context.Products.Include(p => p.Category).AsQueryable();

        if (url == "gunun-firsatlari")
        {
            products = products.Where(p => p.IsOpportunity == true && p.IsActive == true && p.Stock>0);
        }
        else
        {
            products = products.Where(i => i.Category!.Url == url && i.IsActive == true && i.Stock>0);
        }

        ViewBag.realCategory = _context.Categories.Where(x => x.Url == url).FirstOrDefault();
        ViewBag.selectCategory = url;

        return View(products.ToList());
    }
}
