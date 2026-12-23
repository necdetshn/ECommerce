using System.Security.Claims;
using System.Text.Json;
using ECommerce.Contracts.Carts;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.ViewComponents;

public class CartDrawer : ViewComponent
{
    private readonly DataContext _context;
    public CartDrawer(DataContext context)
    {
        _context = context;
    }

    private List<SessionCart> GetSessionCart()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        if (string.IsNullOrEmpty(cartJson))
            return new List<SessionCart>();

        return JsonSerializer.Deserialize<List<SessionCart>>(cartJson) ?? new List<SessionCart>();
    }

    public IViewComponentResult Invoke()
    {
        if (UserClaimsPrincipal.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cart = _context.Carts
                .Include(c => c.Product)
                .ThenInclude(p => p!.Category)
                .Where(c => c.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            return View(cart);
        }
        else
        {
            var sessionCart = GetSessionCart();

            var cart = sessionCart
                .Select(s => new CartEntity
                    {
                        ProductId = s.ProductId,
                        Quantity = s.Quantity,
                        Product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == s.ProductId)
                    })
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            return View(cart);
        }
    }
}