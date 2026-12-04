using Microsoft.AspNetCore.Mvc;
using dotnet_Eticaret.Models;
using dotnet_Eticaret.Areas.Admin.Models.Category;
using System.Globalization;
using System.Security.Claims;


namespace dotnet_Eticaret.Areas.Admin.Controllers;

public class CategoryController : BaseController
{
    public CategoryController(DataContext context) : base(context) { }

    public static string ToSeoUrl(string text)
    {
        return text.ToLower(new CultureInfo("tr-TR"))
            .Replace("ı", "i")
            .Replace("ğ", "g")
            .Replace("ü", "u")
            .Replace("ş", "s")
            .Replace("ö", "o")
            .Replace("ç", "c")
            .Replace(" ", "-");
    }

    public IActionResult Index()
    {
        var categories = _context.Categories.AsQueryable();
        var productCategoryIds = _context.Products.Select(c => c.CategoryId).AsQueryable();

        if (User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId))
            {
                var sellerProductCategoryIds = _context.Products.Where(sp => sp.SellerId == currentUserId).Select(sp => sp.CategoryId);

                productCategoryIds = _context.Products.Where(sp => sp.SellerId == currentUserId).Select(sp => sp.CategoryId);

                categories = categories.Where(s => s.SellerId == currentUserId || s.SellerId == null);
            }
        }

        ViewBag.Products = productCategoryIds.ToList();
        return View(categories.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create");
        }
        return View();
    }
    
    [HttpPost]
    public IActionResult Create(CategoryCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var url = !string.IsNullOrWhiteSpace(model.Url) ? ToSeoUrl(model.Url.Trim()) : ToSeoUrl(model.Name.Trim());

            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
            var isAdmin= User.IsInRole("Admin");
            var category = new Category
            {
                Name = model.Name,
                ClassName = model.ClassName,
                Url = url,
                SellerId = isAdmin ? null : currentUserId
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { 
                    success = true, 
                    message = $"'{category.Name}' kategorisi başarıyla eklendi." });
            }

            TempData["SuccessMessage"] = $"{category.Name} Kategorisi Eklendi";
            return RedirectToAction("Index");
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create", model);
        }
        return View(model);
    }

    [HttpGet]
    [Route("Admin/Category/Edit/{url}")]
    public IActionResult Edit(string url)
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId)){}

        var IsSellerId = _context.Products.Where(p => p.SellerId == currentUserId && p.Id.ToString() == url).ToList();

        if (IsSellerId.Any())
        {
            return Forbid();
        }

        var category = _context.Categories.Select(i => new CategoryEditModel
        {
            Id = i.Id,
            Name = i.Name,
            ClassName = i.ClassName,
            Url = i.Url
        }).FirstOrDefault(c => c.Url == url.ToLower());

        if (category == null)
        {
            return NotFound();
        }
        
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", category);
        }

        return View(category);
    }
    
    [HttpPost]
    [Route("Admin/Category/Edit/{url}")]
    public IActionResult Edit(string url, CategoryEditModel model)
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId)){}

        var IsSellerId = _context.Products.Where(p => p.SellerId == currentUserId || User.IsInRole("Admin")).ToList();

        if (!IsSellerId.Any())
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            var category = _context.Categories.FirstOrDefault(i => i.Id == model.Id);

            if (category != null)
            {
                category.Name = model.Name;
                category.Url = model.Url;

                _context.SaveChanges();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new{
                        success = true, 
                        message = $"'{category.Name}' kategorisi başarıyla güncellendi."});
                }
                TempData["SuccessMessage"] = $"{category.Name} Kategorisi Güncellendi";

                return RedirectToAction("Index");
            }
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", model);
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var category = _context.Categories.Find(id);
        if (category == null)
        {
            return Json(new { 
                success = false, 
                message = "Kategori bulunamadı." });
        }

        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && (category.Id <= 5 || category.SellerId != currentUserId))
        {
            return Json(new { 
                success = false, 
                message = "Bu kategoriyi silmeye yetkiniz yok." });
        }

        var categoryInProduct = _context.Products.Count(c => c.CategoryId == id);
        if (categoryInProduct > 0)
        {
            return Json(new { 
                success = false, 
                message = $"Bu kategoride {categoryInProduct} adet ürün bulunduğu için silinemez!" });
        }

        _context.Categories.Remove(category);
        _context.SaveChanges();

        return Json(new { 
            success = true, 
            message = $"'{category.Name}' kategorisi başarıyla silindi." });
    }

    // [HttpPost]
    // public IActionResult Delete(int id)
    // {
    //     if (User.IsInRole("Admin"))
    //     {
    //         return RedirectToAction("DeleteByAdmin");
    //     }
    //     return RedirectToAction("DeleteBySeller");
    // }

    // [Authorize(Roles = "Admin")]
    // [HttpPost]
    // public IActionResult DeleteByAdmin(int id)
    // {
    //     var category = _context.Categories.Find(id);
    //     var categoryInProduct = _context.Products.Where(c => c.CategoryId == id).Count();
    //     if (category != null && categoryInProduct==0)
    //     {
    //         _context.Categories.Remove(category);
    //         _context.SaveChanges();
    //         TempData["SuccessMessage"] = $"'{category.Name}' kategorisi başarıyla silindi.";
    //     }
    //     else
    //     {
    //         TempData["ErrorMessage"] = $"Bu kategoride {categoryInProduct} adet ürün bulunduğu için silinemez!";        
    //     }
    //     return RedirectToAction("Index");
    // }

    // [Authorize(Roles = "Seller")]
    // [HttpPost]
    // public IActionResult DeleteBySeller(int id)
    // {
    //     var category = _context.Categories.Find(id);
    //     var categoryInProduct = _context.Products.Where(c => c.CategoryId == id).Count();
    //     if (category != null && categoryInProduct==0)
    //     {
    //         _context.Categories.Remove(category);
    //         _context.SaveChanges();
    //         TempData["SuccessMessage"] = $"'{category.Name}' kategorisi başarıyla silindi.";
    //     }
    //     else
    //     {
    //         TempData["ErrorMessage"] = $"Bu kategoride {categoryInProduct} adet ürün bulunduğu için silinemez!";        
    //     }
    //     return RedirectToAction("Index");
    // }
}