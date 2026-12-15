using System.Security.Claims;
using ECommerce.DataAccess.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Controllers;

public class HomeController : BaseController
{   
    public HomeController(DataContext context) : base(context){}
    
    public ActionResult Index()
    {
        var products = _context.Products.Include(p => p.Category).Where(i => i.IsHome==true && i.IsActive && i.Stock>0).ToList();
        return View(products); 
    }

    [HttpGet]
    public async Task<IActionResult> WalletTransactions()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return NotFound();
        }
        
        var transactions = await _context.WalletTransactions
            .Where(w => w.UserId == userId)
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
