using System.Globalization;
using System.Security.Claims;
using ECommerce.Contracts.Products;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace ECommerce.WebUI.Areas.Management.Controllers;

public class ProductController : BaseController
{
    public ProductController(DataContext context) : base(context) { }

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
    
    public async Task<IActionResult> Index(string? q, int categoryId = 0)
    {
        var products = User.IsInRole("Admin")
            ? _context.Products.IgnoreQueryFilters().Include(c => c.Category).Include(p => p.User).AsQueryable()
            : _context.Products.Include(c => c.Category).Include(p => p.User).AsQueryable();
        var categories = _context.Categories.AsQueryable();
        
        ViewBag.SearchTerm = q;

        if (User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId))
            {
                products = products.Where(p => p.SellerId == currentUserId);
                categories = categories.Where(s => s.SellerId == currentUserId || s.SellerId == null);
            }
        }

        ViewBag.Categories = await categories.ToListAsync();

        if (categoryId != 0)
        {
            ViewBag.SelectedCategoryId = categoryId;
            products = products.Where(c => c.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            products = products.Where(p => p.Name.ToLower().Contains(q.ToLower()));
        }

        return View(await products.ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId)){}
               
        ViewBag.Categories = _context.Categories.Where(s => s.SellerId == currentUserId || s.SellerId == null).ToList();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateModel model, List<IFormFile>? Images, int coverImage)
    {
        if (User.IsInRole("Admin"))
        {
            return Forbid();
        }
        if (ModelState.IsValid)
        {
            var url = !string.IsNullOrWhiteSpace(model.Url)
                ? CategoryController.ToSeoUrl(model.Url.Trim())
                : CategoryController.ToSeoUrl(model.Name.Trim());            

            int sellerId = 1;
            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId))
            {
                sellerId = currentUserId;
            }

            var product = new ProductEntity
            {
                Name = model.Name,
                Url = url,
                Price = model.Price ?? 0,
                Stock = model.Stock,
                Description = model.Exception,
                IsActive = model.IsActive,
                IsHome = model.IsHome,
                IsOpportunity = model.IsOpportunity,
                CategoryId = model.CategoryId!.Value,
                SellerId = sellerId,
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            if (Images != null && Images.Count > 0)
            {
                var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image/product");
//TODO: sadasdasd
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                foreach (var image in Images)
                {
                    var formFile = image;

                    var extension = Path.GetExtension(formFile.FileName);
                    var uniqueName = $"{Guid.NewGuid()}{extension}";
                    var diskPath = Path.Combine(uploadDir, uniqueName);
                    
                    using (var stream = new FileStream(diskPath, FileMode.Create))
                    {
                        await formFile.CopyToAsync(stream);
                    }

                    var fileRecord = new ECommerce.Entities.Concrete.FileEntity
                    {
                        UserId = product.SellerId,
                        OriginalName = formFile.FileName,
                        FileName = uniqueName,
                        Extension = extension,
                        ContentType = formFile.ContentType,
                        DiskPath = diskPath,
                        WebRoute = $"/image/product/{uniqueName}",
                        FileSize = formFile.Length,
                    };

                    _context.Files.Add(fileRecord);
                    await _context.SaveChangesAsync(); 

                    var isCover = Images.IndexOf(image) == coverImage;
                    var ProductFileRecord = new ProductFile
                    {
                        ProductId = product.Id,
                        FileId = fileRecord.Id,
                        IsCover = isCover
                    };
                    _context.ProductFiles.Add(ProductFileRecord);
                    
                    if (isCover)
                    {
                        product.Image = uniqueName;
                    }
                }
                
                await _context.SaveChangesAsync();
            } 
            
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { 
                    success = true, 
                    message = $"'{model.Name}' ürünü başarıyla eklendi."
                });
            }

            TempData["SuccessMessage"] = $"'{model.Name}' ürünü başarıyla eklendi.";
            return RedirectToAction("Index");
        } 

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId2)){}
        ViewBag.Categories = _context.Categories.Where(s => s.SellerId == currentUserId2 || s.SellerId == null).ToList();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create", model);
        }

        return View(model);
    } 

    [HttpGet]
    public async Task<IActionResult> Edit(int? id, string? url)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => (id != null && p.Id == id) || (!string.IsNullOrEmpty(url) && p.Url == url));

        if (product == null)
        {
            TempData["ErrorMessage"] = "Ürün bulunamadı.";
            return Json(new { 
                success = false, 
                message = "Silinmiş veya bulunamayan bir ürün düzenlenemez." });
        }

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId) && product.SellerId != currentUserId)
        {
            return Unauthorized();
        }

        var model = new ProductEditModel
        {
            Id = product.Id,
            Name = product.Name,
            Url = product.Url,
            Price = product.Price,
            Stock = product.Stock,
            Image = product.Image,
            Exception = product.Description,
            IsActive = product.IsActive,
            IsHome = product.IsHome,
            IsOpportunity = product.IsOpportunity ?? false,
            CategoryId = product.CategoryId
        };

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.ProductFiles = await _context.ProductFiles
            .Include(pf => pf.File)
            .Where(pf => pf.ProductId == product.Id)
            .ToListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", model);
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductEditModel model, List<IFormFile>? images, int? coverFileId, int? coverNewImageIndex, List<int>? deletedFileIds)
    {
        if (User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == model.Id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "Silinmiş ürün üzerinde güncelleme yapılamaz.";
                return Json(new { 
                    success = false, 
                    message = "Silinmiş ürün üzerinde güncelleme yapılamaz."});
            }

            if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId) && product.SellerId != currentUserId)
            {
                return Unauthorized();
            }

            var url = !string.IsNullOrWhiteSpace(model.Url)
                ? CategoryController.ToSeoUrl(model.Url.Trim())
                : CategoryController.ToSeoUrl(model.Name.Trim());

            product.Name = model.Name;
            product.Url = url;
            product.Price = model.Price ?? 0;
            product.Stock = model.Stock;
            product.Description = model.Exception;
            product.IsActive = model.IsActive;
            product.IsHome = model.IsHome;
            product.IsOpportunity = model.IsOpportunity;
            product.CategoryId = model.CategoryId!.Value;

            if (deletedFileIds != null && deletedFileIds.Count > 0)
            {
                var productFilesToDelete = await _context.ProductFiles
                    .Where(pf => pf.ProductId == product.Id && deletedFileIds.Contains(pf.FileId))
                    .ToListAsync();

                var filesToDelete = await _context.Files
                    .Where(f => deletedFileIds.Contains(f.Id))
                    .ToListAsync();

                foreach (var f in filesToDelete)
                {
                    if (System.IO.File.Exists(f.DiskPath))
                    {
                        System.IO.File.Delete(f.DiskPath);
                    }
                }

                _context.ProductFiles.RemoveRange(productFilesToDelete);
                _context.Files.RemoveRange(filesToDelete);
                await _context.SaveChangesAsync();
            }

            string? newCoverFileName = null;
            if (images != null && images.Count > 0)
            {
                var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image/product");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                for (int i = 0; i < images.Count; i++)
                {
                    var formFile = images[i];
                    if (formFile.Length == 0) continue;

                    var extension = Path.GetExtension(formFile.FileName);
                    var uniqueName = $"{Guid.NewGuid()}{extension}";
                    var diskPath = Path.Combine(uploadDir, uniqueName);

                    using (var stream = new FileStream(diskPath, FileMode.Create))
                    {
                        await formFile.CopyToAsync(stream);
                    }

                    var fileRecord = new ECommerce.Entities.Concrete.FileEntity
                    {
                        UserId = product.SellerId,
                        OriginalName = formFile.FileName,
                        FileName = uniqueName,
                        Extension = extension,
                        ContentType = formFile.ContentType,
                        DiskPath = diskPath,
                        WebRoute = $"/image/product/{uniqueName}",
                        FileSize = formFile.Length,
                    };

                    _context.Files.Add(fileRecord);
                    await _context.SaveChangesAsync();

                    bool isNewCover = coverNewImageIndex.HasValue && coverNewImageIndex.Value == i;
                    var productFileRecord = new ProductFile
                    {
                        ProductId = product.Id,
                        FileId = fileRecord.Id,
                        IsCover = isNewCover
                    };
                    _context.ProductFiles.Add(productFileRecord);

                    if (isNewCover)
                    {
                        newCoverFileName = uniqueName;
                    }
                }

                await _context.SaveChangesAsync();
            }

            var remainingProductFiles = await _context.ProductFiles
                .Include(pf => pf.File)
                .Where(pf => pf.ProductId == product.Id)
                .ToListAsync();

            if (newCoverFileName != null)
            {
                product.Image = newCoverFileName;
                foreach (var pf in remainingProductFiles)
                {
                    pf.IsCover = pf.File.FileName == newCoverFileName;
                }
            }
            else if (coverFileId.HasValue && coverFileId.Value > 0)
            {
                var selectedPf = remainingProductFiles.FirstOrDefault(pf => pf.FileId == coverFileId.Value);
                if (selectedPf != null)
                {
                    product.Image = selectedPf.File.FileName;
                    foreach (var pf in remainingProductFiles)
                    {
                        pf.IsCover = pf.FileId == coverFileId.Value;
                    }
                }
            }
            else
            {
                var currentCover = remainingProductFiles.FirstOrDefault(pf => pf.IsCover);
                if (currentCover != null)
                {
                    product.Image = currentCover.File.FileName;
                }
                else if (remainingProductFiles.Any())
                {
                    remainingProductFiles.First().IsCover = true;
                    product.Image = remainingProductFiles.First().File.FileName;
                }
                else
                {
                    product.Image = null;
                }
            }

            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { 
                    success = true, 
                    message = $"'{product.Name}' ürünü başarıyla güncellendi."
                });
            }

            TempData["SuccessMessage"] = $"'{product.Name}' ürünü başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.ProductFiles = await _context.ProductFiles
            .Include(pf => pf.File)
            .Where(pf => pf.ProductId == model.Id)
            .ToListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", model);
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return Json(new { 
                success = false, 
                message = "Ürün bulunamadı." });
        }

        if (!User.IsInRole("Admin") && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId) && product.SellerId != currentUserId)
        {
            return Json(new { 
                success = false, 
                message = "Bu ürünü silmeye yetkiniz yok." });
        }

        product.IsDeleted = true;
        _context.SaveChanges();

        return Json(new { 
            success = true, 
            message = $"'{product.Name}' ürünü başarıyla silindi."});  
    }
}
