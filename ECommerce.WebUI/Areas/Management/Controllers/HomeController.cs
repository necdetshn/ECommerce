using System.Security.Claims;
using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Areas.Management.Controllers;

public class HomeController : BaseController
{
    public HomeController(DataContext context) : base(context){}

    public IActionResult Index()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        var isSeller = User.IsInRole("Seller");

        if (isSeller)
        {
            ViewBag.products = _context.Products.Count(p => p.SellerId == currentUserId);
            ViewBag.categories = _context.Products.Where(p => p.SellerId == currentUserId).Select(p => p.CategoryId).Distinct().Count();
            ViewBag.productsIsActive = _context.Products.Count(p => p.SellerId == currentUserId && p.IsActive);

            var sellerOrderItems = _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                    .ThenInclude(o => o!.User)
                .Where(oi => oi.Product != null && oi.Product.SellerId == currentUserId)
                .OrderByDescending(oi => oi.Order != null ? oi.Order.CreatedAt : DateTime.MinValue)
                .ToList();

            ViewBag.totalRevenue = sellerOrderItems.Sum(x => x.ProductPrice * x.Quantity);
            ViewBag.totalOrders = sellerOrderItems.Select(x => x.OrderId).Distinct().Count();
            ViewBag.recentOrders = sellerOrderItems.Take(5).ToList();
            ViewBag.lowStockProducts = _context.Products
                .Where(p => p.SellerId == currentUserId && p.Stock < 10)
                .OrderBy(p => p.Stock)
                .Take(5)
                .ToList();
        }
        else
        {
            ViewBag.products = _context.Products.Count();
            ViewBag.categories = _context.Categories.Count();
            ViewBag.productsIsActive = _context.Products.Count(p => p.IsActive);

            var allOrderItems = _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                    .ThenInclude(o => o!.User)
                .OrderByDescending(oi => oi.Order != null ? oi.Order.CreatedAt : DateTime.MinValue)
                .ToList();

            ViewBag.totalRevenue = allOrderItems.Sum(x => x.ProductPrice * x.Quantity);
            ViewBag.totalOrders = allOrderItems.Select(x => x.OrderId).Distinct().Count();
            ViewBag.recentOrders = allOrderItems.Take(5).ToList();
            ViewBag.lowStockProducts = _context.Products
                .Where(p => p.Stock < 10)
                .OrderBy(p => p.Stock)
                .Take(5)
                .ToList();
        }

        return View();
    }
}

// Forbid()	        403	    Bu işlemi yapmaya yetkin yok
// NotFound()	    404	    Aradığın kayıt bulunamadı
// Unauthorized()	401	    Kimlik doğrulaması gerekiyor (genellikle)
// BadRequest()	    400	    Gönderilen istek geçersiz