using dotnet_Eticaret.Areas.Admin.Models;
using dotnet_Eticaret.Areas.Admin.Models.Account;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_Eticaret.Areas.Admin.Controllers;

public class UserController : BaseController
{
    public UserController(DataContext context) : base(context) { }

    public IActionResult Index(int roleId = 0, string? q = null)
    {
        ViewBag.Roles = _context.Roles.ToList();
        ViewBag.SelectedRoleId = roleId;
        ViewBag.SearchTerm = q;
        ViewBag.UserRoles = _context.UserRoles.Include(r => r.Role).ToList();

        var users = _context.Users.AsQueryable();

        if (roleId != 0)
        {
            var userIdsInRole = _context.UserRoles
                .Where(ur => ur.RoleId == roleId)
                .Select(ur => ur.UserId);

            users = users.Where(u => userIdsInRole.Contains(u.Id));
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            users = users.Where(u => u.Name.ToLower().Contains(q.ToLower()) || u.Email.ToLower().Contains(q.ToLower()));
        }

        return View(users.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Roles = _context.Roles.ToList();
        ViewBag.SelectedRoleIds = new List<int>();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Create");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(User model, List<int>? roleIds)
    {
        var nameExists = await _context.Users.AnyAsync(u => u.Name == model.Name);
        var emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email);

        if (nameExists)
        {
            ModelState.AddModelError(nameof(model.Name), "Bu kullanıcı adı kullanılıyor.");
        }

        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
        }

        if (roleIds == null || !roleIds.Any())
        {
            ModelState.AddModelError(string.Empty, "Lütfen kullanıcı için en az bir rol seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Roles = _context.Roles.ToList();
            ViewBag.SelectedRoleIds = roleIds ?? new List<int>();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Create", model);
            }

            return View(model);
        }

        var user = new User
        {
            Name = model.Name,
            Email = model.Email,
            Password = HashPassword(model.Password),
            IsEmailConfirmed = model.IsEmailConfirmed,
            Wallet = model.Wallet
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        if (roleIds != null && roleIds.Any())
        {
            foreach (var roleId in roleIds.Distinct())
            {
                _context.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = roleId
                });
            }
            await _context.SaveChangesAsync();
        }

        var walletTransaction = new WalletTransaction
        {
            UserId = user.Id,
            Amount = model.Wallet,
        };

        _context.WalletTransactions.Add(walletTransaction);
        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { 
                success = true, 
                message = $"'{model.Name}' kullanıcısı başarıyla oluşturuldu." });
        }

        TempData["SuccessMessage"] = $"{model.Name} kullanıcısı başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
            return RedirectToAction("Index");
        }

        var currentRoleIds = await _context.UserRoles
            .Where(ur => ur.UserId == id)
            .Select(ur => ur.RoleId)
            .ToListAsync();

        ViewBag.CurrentRoleIds = currentRoleIds;
        ViewBag.Roles = await _context.Roles.ToListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", user);
        }

        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(User model, List<int>? roleIds)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == model.Id);

        if (user == null)
        {
            TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
            return RedirectToAction("Index");
        }

        var nameExists = await _context.Users.AnyAsync(u => u.Name == model.Name && u.Id != model.Id);
        var emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email && u.Id != model.Id);

        if (nameExists)
        {
            ModelState.AddModelError(nameof(model.Name), "Bu kullanıcı adı kullanımda.");
        }

        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
        }

        if (roleIds == null || !roleIds.Any())
        {
            ModelState.AddModelError(string.Empty, "Lütfen kullanıcı için en az bir rol seçiniz.");
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.Remove(nameof(model.Password));
        }
        else if (model.Password.Length < 6)
        {
            ModelState.AddModelError(nameof(model.Password), "Şifre en az 6 karakter olmalıdır.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.CurrentRoleIds = roleIds ?? new List<int>();
            ViewBag.Roles = await _context.Roles.ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Edit", model);
            }

            return View(model);
        }

        user.Name = model.Name;
        user.Email = model.Email;
        user.IsEmailConfirmed = model.IsEmailConfirmed;
        
        if (user.Wallet != model.Wallet)
        {
            var walletTransaction = new WalletTransaction
            {
                UserId = user.Id,
                Amount =  model.Wallet - user.Wallet,
                Description = "Yönetici Bakiye Güncelleme",
            };

            _context.WalletTransactions.Add(walletTransaction);

            user.Wallet = model.Wallet;
        }

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.Password = HashPassword(model.Password);
        }

        var existingUserRoles = await _context.UserRoles.Where(ur => ur.UserId == user.Id).ToListAsync();
        _context.UserRoles.RemoveRange(existingUserRoles);

        if (roleIds != null && roleIds.Any())
        {
            foreach (var rId in roleIds.Distinct())
            {
                _context.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = rId
                });
            }
        }

        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { success = true, message = $"'{user.Name}' kullanıcısı başarıyla güncellendi." });
        }

        TempData["SuccessMessage"] = $"{user.Name} kullanıcısı başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return Json(new { 
                success = false, 
                message = "Silinmek istenen kullanıcı bulunamadı."});
        }

        if (User.Identity?.Name != null && user.Name.Equals(User.Identity.Name, StringComparison.OrdinalIgnoreCase))
        {
            return Json(new { 
                success = false, 
                message = "Şu anda oturum açmış olduğunuz kendi hesabınızı silemezsiniz."});
        }

        var userRoles = await _context.UserRoles.Include(ur => ur.Role).Where(ur => ur.UserId == id).ToListAsync();
        var isAdmin = userRoles.Any(ur => ur.Role != null && ur.Role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase));
        if (isAdmin)
        {
            var adminCount = await _context.UserRoles
                .CountAsync(ur => ur.Role != null && ur.Role.Name == "Admin");

            if (adminCount <= 1)
            {
                return Json(new { 
                    success = false, 
                    message = "Sistemde en az bir yönetici bulunmalıdır. Son Admin kullanıcısı silinemez."});
            }
        }

        user.IsDeleted = true;
        await _context.SaveChangesAsync();

        return Json(new { 
            success = true,
            message = $"{user.Name} kullanıcısı başarıyla silindi."});
    }

    [HttpGet]
    public async Task<IActionResult> WalletTransactions(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }
        
        var transactions = await _context.WalletTransactions
            .Where(w => w.UserId == id)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

        ViewBag.UserName = user.Name;
        ViewBag.CurrentWallet = user.Wallet;

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("WalletTransactions", transactions);
        }
        return View("WalletTransactions", transactions);
    }
}