using System.Security.Claims;
using System.Text.Json;
using ECommerce.Contracts.Carts;
using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Controllers
{
    public class ProductController : BaseController
    {
        public ProductController(DataContext context) : base(context){}

        public IActionResult Index(string? q, int i = 0)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Stock > 0);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var searchTerm = q.Trim().ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    (p.Category != null &&
                    p.Category.Name.ToLower().Contains(searchTerm)));
            }

            var totalCount = query.Count();

            var products = query
                .OrderBy(p => p.Id)
                .Skip(i)
                .Take(8)
                .ToList();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(
                    "~/Views/Shared/Partials/_ProductCards.cshtml",
                    products
                );
            }

            ViewBag.SearchTerm = q;
            ViewBag.TotalCount = totalCount;

            return View(products);
        }

        [Route("Product/Details/{url}")]
        public ActionResult Details(string url)
        {
            var product = _context.Products
                .Include(p => p.User)
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Url == url);


            int inCart = 0;
            if (product != null)
            {
                if (User.Identity?.IsAuthenticated == true && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                {
                    inCart = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductId == product.Id)?.Quantity ?? 0;
                }
                else
                {
                    var cartJson = HttpContext.Session.GetString("Cart");
                    if (!string.IsNullOrEmpty(cartJson))
                    {
                        var sessionCart = JsonSerializer.Deserialize<List<SessionCart>>(cartJson);
                        inCart = sessionCart?.FirstOrDefault(c => c.ProductId == product.Id)?.Quantity ?? 0;
                    }
                }
            }

            ViewBag.cartOrSessionQuantity = inCart;

            return View(product);
        }
    }
}
