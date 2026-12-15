using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Paddings;

namespace ECommerce.WebUI.Controllers;

public class SellerController : BaseController
{
    public SellerController(DataContext context) : base(context) { }

    [HttpGet]
    [Route("Seller")]
    public IActionResult Default()
    {
        return RedirectToAction("Index", new { username = "seller1" });
    }

    [HttpGet]
    [Route("Seller/{username}")]
    public async Task<IActionResult> Index(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return NotFound();
        }

        var seller = await _context.Users.Include(u => u.UserRole).Where(x => x.UserRole!.RoleId == 2)
            .FirstOrDefaultAsync(u => u.Name.ToLower() == username.ToLower());

        if (seller == null && int.TryParse(username, out int sellerId))
        {
            seller = await _context.Users.FirstOrDefaultAsync(u => u.Id == sellerId);
        }

        if (seller == null)
        {
            TempData["ErrorMessage"] = $"'{username}' adında bir mağaza bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        // Satıcıya ait aktif ürünleri kategorileriyle birlikte çek
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.SellerId == seller.Id && p.IsActive)
            .ToListAsync();

        ViewBag.Seller = seller;
        ViewBag.SellerName = seller.Name;

        return View(products);
    }
}
