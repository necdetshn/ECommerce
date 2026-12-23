using System.Security.Claims;
using System.Text.Json;
using ECommerce.Contracts.Favorites;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Controllers;

public class FavoriteController : BaseController
{
    public FavoriteController(DataContext context) : base(context) { }

    private List<SessionFavorite> GetSessionFavorite()
    {
        var favoriteJson = HttpContext.Session.GetString("Favorite");

        if (string.IsNullOrEmpty(favoriteJson))
        {
            return new List<SessionFavorite>();
        }
        return JsonSerializer.Deserialize<List<SessionFavorite>>(favoriteJson) ?? new List<SessionFavorite>();
    }

    private bool SaveSessionFavorite(int productId)
    {
        var favorite = GetSessionFavorite();
        var favoriteItem = favorite.FirstOrDefault(c => c.ProductId == productId);
        bool isFavorited;

        if (favoriteItem == null)
        {
            favorite.Add(new SessionFavorite
            {
                ProductId = productId
            });
            isFavorited = true;
        }
        else
        {
            favorite.Remove(favoriteItem);
            isFavorited = false;
        }

        var json = JsonSerializer.Serialize(favorite);
        HttpContext.Session.SetString("Favorite", json);

        return isFavorited;
    }

    public IActionResult GetFavoriteCount()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var count = _context.Favorites.Count(c => c.UserId == userId);
            return Json(new { favoriteCount = count });
        }
        else
        {
            var count = GetSessionFavorite().Count();
            return Json(new { favoriteCount = count });
        }
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var favorite = _context.Favorites
                .Include(c => c.Product)
                .ThenInclude(p => p!.Category)
                .Where(c => c.UserId == userId)
                .ToList();

            return View(favorite);
        }
        else
        {
            var sessionFavorite = GetSessionFavorite();

            var favorite = sessionFavorite.Select(s => new FavoriteEntity
            {
                ProductId = s.ProductId,
                Product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == s.ProductId)
            }).ToList();

            return View(favorite);
        }
    }

    [HttpPost]
    public IActionResult Add(int productId)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var favoriteItem = _context.Favorites.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
            bool isFavorited;

            if (favoriteItem == null)
            {
                _context.Favorites.Add(new FavoriteEntity
                {
                    UserId = userId,
                    ProductId = productId
                });
                isFavorited = true;
            }
            else
            {
                _context.Favorites.Remove(favoriteItem);
                isFavorited = false;
            }

            _context.SaveChanges();

            var totalCount = _context.Favorites.Count(c => c.UserId == userId);

            return Json(new
            {
                success = true,
                isFavorited = isFavorited,
                favoriteCount = totalCount
            });
        }
        else
        {
            var isFavorited = SaveSessionFavorite(productId);

            return Json(new
            {
                success = true,
                isFavorited = isFavorited,
                favoriteCount = GetSessionFavorite().Count()
            });
        }
    }
}
