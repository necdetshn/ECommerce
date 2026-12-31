using System.ComponentModel.DataAnnotations;
using ECommerce.Business.Integrations.Email;
using ECommerce.Business.Integrations.Email.Templates;
using ECommerce.Business.Settings;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebUI.Controllers;

public class EmailController : Controller
{
    private readonly IEmailService _emailService;
    private readonly TokenSettings _tokenSettings;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        IEmailService emailService,
        IOptionsSnapshot<TokenSettings> tokenSettings,
        ILogger<EmailController> logger)
    {
        _emailService = emailService;
        _tokenSettings = tokenSettings.Value;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Test()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string toEmail, string? userName, string emailType = "welcome")
    {
        if (string.IsNullOrWhiteSpace(toEmail) ||
            !new EmailAddressAttribute().IsValid(toEmail))
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir alıcı e-posta adresi giriniz.";
            return RedirectToAction(nameof(Test));
        }

        var name = string.IsNullOrWhiteSpace(userName) ? "Değerli Kullanıcımız" : userName.Trim();

        try
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            switch (emailType?.ToLower())
            {
                case "reset":
                    var resetLink = $"{baseUrl}/Account/ResetPassword?token=demo-reset-token-xyz123";
                    await _emailService.SendAsync(
                        toEmail, PasswordResetTemplate.Subject,
                        PasswordResetTemplate.Create(name, resetLink, _tokenSettings.PasswordResetMinutes),
                        HttpContext.RequestAborted);
                    TempData["SuccessMessage"] = $"🔐 Şifre Sıfırlama şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                case "confirm":
                    var confirmLink = $"{baseUrl}/Account/ConfirmEmail?token=demo-confirm-token-abc456";
                    await _emailService.SendAsync(
                        toEmail, EmailConfirmationTemplate.Subject,
                        EmailConfirmationTemplate.Create(name, confirmLink),
                        HttpContext.RequestAborted);
                    TempData["SuccessMessage"] = $"✉️ E-posta Onaylama şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                case "welcome":
                    await _emailService.SendAsync(
                        toEmail, WelcomeEmailTemplate.Subject,
                        WelcomeEmailTemplate.Create(name, baseUrl),
                        HttpContext.RequestAborted);
                    TempData["SuccessMessage"] = $"🎉 Hoş Geldin şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                default:
                    await _emailService.SendAsync(
                        toEmail,
                        "MailKit Test - E-Ticaret",
                        "Merhaba! E-posta altyapınız başarıyla çalışıyor.",
                        HttpContext.RequestAborted
                    );
                    TempData["SuccessMessage"] = $"Basit test e-postası başarıyla '{toEmail}' adresine iletildi.";
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gönderimi başarısız oldu: {Message}", ex.Message);
            TempData["ErrorMessage"] = $"E-posta gönderilemedi: {ex.Message}";
        }

        return RedirectToAction(nameof(Test));
    }
}
