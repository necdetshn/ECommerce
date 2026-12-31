using System.Security.Claims;
using System.Text.Json;
using ECommerce.Business.Integrations.Email;
using ECommerce.Business.Integrations.Email.Templates;
using ECommerce.Business.Settings;
using Microsoft.Extensions.Options;
using ECommerce.Contracts.Accounts;
using ECommerce.Contracts.Carts;
using ECommerce.Contracts.Favorites;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Controllers;

public class AccountController : BaseController
{
    private readonly IEmailService _emailService;
    private readonly TokenSettings _tokenSettings;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        DataContext context,
        IEmailService emailService,
        IOptionsSnapshot<TokenSettings> tokenSettings,
        ILogger<AccountController> logger) : base(context)
    {
        _emailService = emailService;
        _tokenSettings = tokenSettings.Value;
        _logger = logger;
    }

    private void AddCartAndFavorites(int userId)
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        if (!string.IsNullOrEmpty(cartJson))
        {
            var sessionCart = JsonSerializer.Deserialize<List<SessionCart>>(cartJson);

            if (sessionCart != null && sessionCart.Any())
            {
                var dbCart = _context.Carts.Where(c => c.UserId == userId).ToList();

                foreach (var item in sessionCart)
                {
                    var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId && !p.IsDeleted && p.IsActive);
                     if (product == null)
                    {
                        continue;
                    } 

                    var existingItem = dbCart.FirstOrDefault(c => c.ProductId == item.ProductId);

                    if (existingItem != null)
                    {
                        existingItem.Quantity = Math.Min(existingItem.Quantity + item.Quantity, product.Stock);
                    }
                    else
                    {
                        _context.Carts.Add(new CartEntity
                        {
                            UserId = userId,
                            ProductId = item.ProductId,
                            Quantity = Math.Min(item.Quantity, product.Stock),
                        });
                    }
                }

                _context.SaveChanges(); 
                HttpContext.Session.Remove("Cart"); 
            }
        }

        var favoriteJson = HttpContext.Session.GetString("Favorite");
        if (!string.IsNullOrEmpty(favoriteJson))
        {
            var sessionFavorites = JsonSerializer.Deserialize<List<SessionFavorite>>(favoriteJson);

            if (sessionFavorites != null && sessionFavorites.Any())
            {
                var dbFavorites = _context.Favorites.Where(f => f.UserId == userId).ToList();

                foreach (var item in sessionFavorites)
                {
                    var alreadyFavorited = dbFavorites.Any(f => f.ProductId == item.ProductId);

                    if (!alreadyFavorited)
                    {
                        _context.Favorites.Add(new FavoriteEntity
                        {
                            UserId = userId,
                            ProductId = item.ProductId,
                        });
                    }
                }

                _context.SaveChanges(); 
                HttpContext.Session.Remove("Favorite"); 
            }
        }
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "Başarıyla çıkış yaptınız.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult LogIn(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> LogIn(LogIn model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userNameOrEmail = model.UserNameOrEmail.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == userNameOrEmail || u.Email == userNameOrEmail);

        if (user == null || user.Password != HashPassword(model.Password))
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı, e-posta veya şifre hatalı.");
            return View(model);
        }

        // E-posta Doğrulama Kontrolü
        if (!user.IsEmailConfirmed)
        {
            ViewBag.ShowResendConfirmation = true;
            ViewBag.UnconfirmedEmail = user.Email;
            ModelState.AddModelError(string.Empty, "E-posta adresiniz henüz doğrulanmamıştır. Lütfen gelen kutunuzdaki onay bağlantısına tıklayarak hesabınızı aktif ediniz.");
            return View(model);
        }

        // Yeni Kayıt Olan Kişi Giriş Yapınca Hoş Geldin E-postası Gönderimi
        if (!user.IsReceivedWelcomeEmail)
        {
            try
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                await _emailService.SendAsync(
                    user.Email, WelcomeEmailTemplate.Subject,
                    WelcomeEmailTemplate.Create(user.Name, baseUrl),
                    HttpContext.RequestAborted);
                user.IsReceivedWelcomeEmail = true;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hoş geldin e-postası gönderilirken hata oluştu. Kullanıcı: {Email}", user.Email);
            }
        }

        var roles = await _context.UserRoles.Where(ur => ur.UserId == user.Id).Select(ur => ur.Role!.Name).ToListAsync();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            });

        AddCartAndFavorites(user.Id);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        TempData["SuccessMessage"] = $"Hoş geldin, {user.Name}!";

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult SignUp(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SignUp(SignUp model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nameExists = await _context.Users.AnyAsync(u => u.Name == model.Name);
        var emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email);

        if (nameExists)
        {
            ModelState.AddModelError(nameof(model.Name), "Bu kullanıcı adı kullanılıyor.");
            return View(model);
        }

        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            return View(model);
        }

        var customerRole = await _context.Roles.SingleAsync(r => r.Name == "Customer");

        var confirmationToken = Guid.NewGuid().ToString("N");

        var user = new UserEntity
        {
            Name = model.Name,
            Email = model.Email,
            Password = HashPassword(model.Password),
            IsEmailConfirmed = false,
            EmailConfirmationToken = confirmationToken,
            EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24),
            IsReceivedWelcomeEmail = false
        };

        _context.Users.Add(user);
        _context.UserRoles.Add(new UserRoleEntity { User = user, RoleId = customerRole.Id });
        
        await _context.SaveChangesAsync();
        
        var walletTransaction =new WalletTransactionEntity
        {
            UserId = user.Id,
            Amount = user.Wallet,
        };

        _context.WalletTransactions.Add(walletTransaction);

        await _context.SaveChangesAsync();

        var confirmLink = Url.Action("ConfirmEmail", "Account", new { token = confirmationToken }, Request.Scheme);

        try
        {
            await _emailService.SendAsync(
                user.Email, EmailConfirmationTemplate.Subject,
                EmailConfirmationTemplate.Create(user.Name, confirmLink!),
                HttpContext.RequestAborted);
            TempData["SuccessMessage"] = "Hesabınız başarıyla oluşturuldu! E-postanıza gönderdiğimiz aktivasyon bağlantısına tıklayın.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktivasyon e-postası gönderilemedi: {Email}", user.Email);
            TempData["WarningMessage"] = "Hesabınız oluşturuldu fakat aktivasyon e-postası gönderilirken geçici bir sorun oluştu. Giriş sayfasından 'Onay Mailini Tekrar Gönder' butonunu kullanabilirsiniz.";
        }

        return RedirectToAction(nameof(LogIn));
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            ViewBag.Status = "Invalid";
            ViewBag.Message = "Geçersiz doğrulama bağlantısı.";
            return View();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.EmailConfirmationToken == token);

        if (user == null)
        {
            ViewBag.Status = "Invalid";
            ViewBag.Message = "Aktivasyon bağlantısı geçersiz veya daha önce kullanılmış.";
            return View();
        }

        if (user.EmailConfirmationTokenExpiresAt.HasValue && user.EmailConfirmationTokenExpiresAt.Value < DateTime.UtcNow)
        {
            ViewBag.Status = "Expired";
            ViewBag.Email = user.Email;
            ViewBag.Message = "Aktivasyon bağlantısının süresi dolmuş (bağlantılar 24 saat geçerlidir). Lütfen yeni bir onay bağlantısı talep ediniz.";
            return View();
        }

        user.IsEmailConfirmed = true;
        user.EmailConfirmationToken = null;
        user.EmailConfirmationTokenExpiresAt = null;
        await _context.SaveChangesAsync();

        ViewBag.Status = "Success";
        ViewBag.UserName = user.Name;
        ViewBag.Message = "E-posta adresiniz başarıyla doğrulandı! Artık hesabınıza giriş yapabilirsiniz.";

        return View();
    }

    [HttpGet]
    public IActionResult ResendConfirmation(string? email = null)
    {
        var model = new ResendConfirmation { Email = email ?? string.Empty };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation(ResendConfirmation model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email.Trim());

        if (user == null)
        {
            TempData["SuccessMessage"] = "Eğer bu e-posta adresi sistemimizde kayıtlı ise onay bağlantısı tekrar gönderilmiştir.";
            return RedirectToAction(nameof(LogIn));
        }

        if (user.IsEmailConfirmed)
        {
            TempData["SuccessMessage"] = "E-posta adresiniz zaten onaylanmıştır. Doğrudan giriş yapabilirsiniz.";
            return RedirectToAction(nameof(LogIn));
        }

        user.EmailConfirmationToken = Guid.NewGuid().ToString("N");
        user.EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24);
        await _context.SaveChangesAsync();

        var confirmLink = Url.Action("ConfirmEmail", "Account", new { token = user.EmailConfirmationToken }, Request.Scheme);

        try
        {
            await _emailService.SendAsync(
                user.Email, EmailConfirmationTemplate.Subject,
                EmailConfirmationTemplate.Create(user.Name, confirmLink!),
                HttpContext.RequestAborted);
            TempData["SuccessMessage"] = "Aktivasyon bağlantısı e-posta adresinize tekrar gönderildi. Lütfen gelen kutunuzu kontrol ediniz.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrar aktivasyon e-postası gönderilemedi: {Email}", user.Email);
            TempData["ErrorMessage"] = "E-posta gönderilirken bir hata oluştu. Lütfen biraz sonra tekrar deneyiniz.";
        }

        return RedirectToAction(nameof(LogIn));
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPassword model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email.Trim());

        if (user != null)
        {
            user.PasswordResetToken = Guid.NewGuid().ToString("N");
            user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(_tokenSettings.PasswordResetMinutes);
            await _context.SaveChangesAsync();

            var resetLink = Url.Action("ResetPassword", "Account", new { token = user.PasswordResetToken }, Request.Scheme);

            try
            {
                await _emailService.SendAsync(
                    user.Email, PasswordResetTemplate.Subject,
                    PasswordResetTemplate.Create(user.Name, resetLink!, _tokenSettings.PasswordResetMinutes),
                    HttpContext.RequestAborted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifre sıfırlama e-postası gönderilemedi: {Email}", user.Email);
            }
        }

        TempData["SuccessMessage"] = "Şifre sıfırlama talebiniz alındı.";
        return RedirectToAction(nameof(LogIn));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            TempData["ErrorMessage"] = "Geçersiz şifre sıfırlama bağlantısı.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == token);

        if (user == null || (user.PasswordResetTokenExpiresAt.HasValue && user.PasswordResetTokenExpiresAt.Value < DateTime.UtcNow))
        {
            TempData["ErrorMessage"] = "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş. Lütfen yeniden şifre sıfırlama talebinde bulununuz.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        var model = new ResetPassword { Token = token };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPassword model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.PasswordResetToken == model.Token);

        if (user == null || (user.PasswordResetTokenExpiresAt.HasValue && user.PasswordResetTokenExpiresAt.Value < DateTime.UtcNow))
        {
            TempData["ErrorMessage"] = "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        // Yeni şifre eski şifre ile aynı olmasın kontrolü
        if (HashPassword(model.Password) == user.Password)
        {
            ModelState.AddModelError(nameof(model.Password), "Yeni şifreniz eski şifreniz ile aynı olamaz.");
            return View(model);
        }

        user.Password = HashPassword(model.Password);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiresAt = null;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Şifreniz başarıyla sıfırlandı! Yeni şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(LogIn));
    }

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
        {
            return Challenge();
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        var model = new Settings
        {
            Name = user.Name,
            Email = user.Email
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Settings(Settings model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
        {
            return Challenge();
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        var NameExists = await _context.Users.AnyAsync(u => u.Id != id && u.Name == model.Name);

        var EmailExists = await _context.Users.AnyAsync(u => u.Id != id && u.Email == model.Email);

        if (NameExists)
        {
            ModelState.AddModelError(
                nameof(model.Name),
                "Bu kullanıcı adı kullanılıyor.");
        }

        if (EmailExists)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Bu e-posta adresi zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        user.Name = model.Name;
        user.Email = model.Email;

        await _context.SaveChangesAsync();

        var authentication = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var claims = User.Claims.Where(c => c.Type != ClaimTypes.Name && c.Type != ClaimTypes.Email).ToList();

        claims.Add(new Claim(ClaimTypes.Name, user.Name));
        claims.Add(new Claim(ClaimTypes.Email, user.Email));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            authentication.Properties);

        TempData["SuccessMessage"] = "Hesap bilgileriniz güncellendi.";

        return RedirectToAction(nameof(Settings));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePassword model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
        {
            return Challenge();
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        if (HashPassword(model.CurrentPassword) != user.Password)
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut şifreniz hatalı.");
            return View(model);
        }

        // Yeni şifre eskisinin aynısı olmasın kontrolü
        if (HashPassword(model.NewPassword) == user.Password)
        {
            ModelState.AddModelError("", "Yeni şifreniz mevcut şifreniz ile aynı olamaz.");
            return View(model);
        }

        user.Password = HashPassword(model.NewPassword);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi.";

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Coupon()
    {   
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        ViewBag.UsedCouponIds = _context.CouponUsages.Where(u => u.UserId == userId)
                                                     .Select(u => u.CouponId)
                                                     .ToList();

        var myCoupons = _context.Coupons.Include(u => u.User)
                                            .ThenInclude(r => r!.UserRole)
                                            .ThenInclude(r => r!.Role)
                                        .Where(c => !c.IsDeleted && c.IsActive && 
                                                !_context.CouponRules.Any(r => r.CouponId == c.Id && r.CouponTypeId == 3 && r.TargetId != userId))
                                        .OrderByDescending(c => c.CreatedAt)
                                        .ToList();

        return View(myCoupons);
    }
}