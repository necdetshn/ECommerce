using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Areas.Management.Controllers;

public class RoleController : BaseController
{
    public RoleController(DataContext context) : base(context) { }

    public IActionResult Index()
    {
        var role = _context.Roles.ToList();
        ViewBag.UserRoles = _context.UserRoles.ToList();
        return View(role);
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
    public async Task<IActionResult> Create(RoleEntity model)
    {
        var nameExists = await _context.Roles.AnyAsync(u => u.Name == model.Name);

        if (nameExists)
        {
            ModelState.AddModelError(nameof(model.Name), "Bu rol adı zaten var.");
        }

        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Create", model);
            }
            return View(model);
        }

        var role = new RoleEntity
        {
            Name = model.Name 
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { 
                success = true, 
                message = $"{model.Name} rolü başarıyla oluşturuldu." 
            });
        }

        TempData["SuccessMessage"] = $"{model.Name} rolü başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(p => p.Id == id);

        if (role == null)
        {
            TempData["ErrorMessage"] = "Rol bulunamadı.";
            return RedirectToAction("Index");
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("Edit", role);
        }

        return View(role);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(RoleEntity model)
    {
        var nameExists = await _context.Roles.AnyAsync(r => r.Name == model.Name && r.Id != model.Id);

        if (nameExists)
        {
            ModelState.AddModelError(nameof(model.Name), "Bu rol adı zaten kullanımda.");
        }

        if (!ModelState.IsValid)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Edit", model);
            }
            return View(model);
        }

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == model.Id);

        if (role == null)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { 
                    success = false, 
                    message = "Rol bulunamadı." 
                });
            }
            TempData["ErrorMessage"] = "Rol bulunamadı.";
            return RedirectToAction("Index");
        }

        role.Name = model.Name;
        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { 
                success = true, 
                message = $"{role.Name} rolü başarıyla güncellendi." 
            });
        }

        TempData["SuccessMessage"] = $"{role.Name} rolü başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _context.Roles.FindAsync(id);

        if (role == null)
        {
            return Json(new { 
                success = false, 
                message = "Silinmek istenen rol bulunamadı." 
            });
        }

        if (await _context.UserRoles.AnyAsync(ur => ur.RoleId == id))
        {
            return Json(new { 
                success = false, 
                message = "Bu rol kullanıcılara atanmış olduğu için silinemez." 
            });
        }

        if (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            return Json(new { 
                success = false, 
                message = "Sistem için kritik olan 'Admin' rolü silinemez." 
            });
        }

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();

        return Json(new { 
            success = true, 
            message = $"{role.Name} rolü başarıyla silindi." 
        });
    }
}
