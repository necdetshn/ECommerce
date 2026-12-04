using System.Globalization;
using System.Security.Claims;
using dotnet_Eticaret.Areas.Admin.Models.Coupon;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_Eticaret.Areas.Admin.Controllers;

public class CouponController : BaseController
{
    public CouponController(DataContext context) : base(context) { }

    private async Task RuleViewBags()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        var isSeller = User.IsInRole("Seller") && !User.IsInRole("Admin");

        ViewBag.CouponTypes = await _context.CouponTypes.ToListAsync();
        ViewBag.Categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name })
            .ToListAsync();

        ViewBag.Products = await _context.Products
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name })
            .ToListAsync();

        ViewBag.Sellers = await _context.UserRoles
            .Include(ur => ur.User)
            .Include(ur => ur.Role)
            .Where(ur => ur.Role.Name == "Seller")
            .Select(ur => new { Id = ur.User.Id, Name = ur.User.Name + " (" + ur.User.Email + ")" })
            .ToListAsync();

        ViewBag.Users = await _context.Users
            .OrderBy(u => u.Name)
            .Select(u => new { u.Id, Name = u.Name + " (" + u.Email + ")" })
            .ToListAsync();

        if (isSeller)
        {
            ViewBag.Products = await _context.Products
                .Where(p => p.SellerId == currentUserId)
                .ToListAsync();

            ViewBag.CouponTypes = await _context.CouponTypes
                .Where(c => c.Id != 2)
                .ToListAsync();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        var couponsQuery = _context.Coupons.Include(c => c.User).AsQueryable();

        if (User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
            couponsQuery = couponsQuery.Where(c => c.UserId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLower();
            couponsQuery = couponsQuery.Where(c => c.Code.ToLower().Contains(search) || 
                                                  (c.Name != null && c.Name.ToLower().Contains(search)));
            ViewBag.SearchTerm = q;
        }

        var coupons = await couponsQuery.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return View(coupons);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await RuleViewBags();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Coupon model, List<int>? ruleTypeIds, List<int>? targetIds)
    {
        if (!string.IsNullOrWhiteSpace(model.Code))
        {
            model.Code = model.Code.Trim().ToUpper();
        }

        if (model.StartDate < DateTime.Now.AddMinutes(-5))
        {
            ModelState.AddModelError("StartDate", "Başlangıç tarihi geçmiş bir tarih olamaz.");
        }

        if (model.EndDate.HasValue && model.EndDate.Value <= model.StartDate && model.StartDate < DateTime.Now)
        {
            ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden sonraki bir tarih olmalıdır.");
        }

        if (await _context.Coupons.AnyAsync(c => c.Code == model.Code))
        {
            ModelState.AddModelError("Code", "Bu kupon kodu zaten kullanımda.");
        }

        if (!ModelState.IsValid)
        {
            await RuleViewBags();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Create", model);
            }
            return View(model);
        }

        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);

        var newCoupon = new Coupon
        {
            Name = model.Name,
            Code = model.Code,
            Quantity = model.Quantity,
            Reuse = model.Reuse,
            MinimumOrderAmount = model.MinimumOrderAmount,
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            UserId = currentUserId,
            IsActive = true,
            IsDeleted = false,
            IsCombinable = model.IsCombinable,
        };

        _context.Coupons.Add(newCoupon);
        await _context.SaveChangesAsync();

       
         if (ruleTypeIds != null && targetIds != null)
        {
            var couponRules = ruleTypeIds
                .Zip(targetIds, (typeId, targetId) => new CouponRule
                {
                    CouponId = newCoupon.Id,
                    CouponTypeId = typeId,
                    TargetId = targetId
                })
                .Where(r => r.TargetId > 0)
                .DistinctBy(r => (r.CouponTypeId, r.TargetId))
                .ToList();
                
            if (couponRules.Any())
            {
                await _context.CouponRules.AddRangeAsync(couponRules);
                await _context.SaveChangesAsync();
            }
        }
        

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { 
                success = true, 
                message = $"'{newCoupon.Code}' kuponu başarıyla oluşturuldu." 
            });
        }

        TempData["SuccessMessage"] = $"'{newCoupon.Code}' kuponu başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == id);

        if (coupon == null)
        {
            return NotFound();
        }

        if (User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
            if (coupon.UserId != currentUserId)
            {
                return Forbid();
            }
        }

        await RuleViewBags();
        ViewBag.ExistingRules = await _context.CouponRules.Where(r => r.CouponId == id).ToListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", coupon);
        }

        return View(coupon);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Coupon model, List<int>? ruleTypeIds, List<int>? targetIds)
    {
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == model.Id);
        if (coupon == null)
        {
            return NotFound();
        }

        if (User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
            if (coupon.UserId != currentUserId)
            {
                return Forbid();
            }
        }

        if (!string.IsNullOrWhiteSpace(model.Code))
        {
            model.Code = model.Code.Trim().ToUpper();
        }

        if (await _context.Coupons.AnyAsync(c => c.Id != model.Id && c.Code == model.Code))
        {
            ModelState.AddModelError("Code", "Bu kupon kodu başka bir kuponda kullanılıyor.");
        }

        if (model.EndDate.HasValue && model.EndDate.Value <= model.StartDate)
        {
            ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden sonraki bir tarih olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            await RuleViewBags();
            ViewBag.ExistingRules = await _context.CouponRules.Where(r => r.CouponId == model.Id).ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Edit", model);
            }
            return View(model);
        }

        coupon.Code = model.Code;
        coupon.Name = model.Name;
        coupon.DiscountType = model.DiscountType;
        coupon.DiscountValue = model.DiscountValue;
        coupon.MinimumOrderAmount = model.MinimumOrderAmount ?? 0;
        coupon.Quantity = model.Quantity;
        coupon.StartDate = model.StartDate;
        coupon.EndDate = model.EndDate;
        coupon.Reuse = model.Reuse;
        coupon.IsCombinable = model.IsCombinable;

        var existingRules = await _context.CouponRules.Where(r => r.CouponId == coupon.Id).ToListAsync();
        _context.CouponRules.RemoveRange(existingRules);

        if (ruleTypeIds != null && targetIds != null)
        {
            var rules = ruleTypeIds.Zip(targetIds, (typeId, targetId) => new CouponRule
            {
                CouponId = coupon.Id,
                CouponTypeId = typeId,
                TargetId = targetId
            }).Where(r => r.TargetId > 0);

            _context.CouponRules.AddRange(rules);
        }

        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { 
                success = true, 
                message = "Kupon ve kuralları başarıyla güncellendi." 
            });
        }

        TempData["SuccessMessage"] = "Kupon güncellendi.";
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == id);
        if (coupon == null)
        {
            return Json(new { 
                success = false, 
                message = "Kupon bulunamadı." 
            });
        }

        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        if (coupon.UserId != currentUserId || !User.IsInRole("Admin"))
        {
            if (coupon.UserId != currentUserId)
            {
                return Json(new { 
                    success = false, 
                    message = "Bu kuponu silme yetkiniz bulunmuyor." 
                });
            }
        }

        coupon.IsDeleted = true;
        await _context.SaveChangesAsync();

        return Json(new { 
            success = true, 
            message = "Kupon başarıyla silindi." 
        });
    }
}
