using System.ComponentModel.DataAnnotations;
using ECommerce.Integrations.Email.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebUI.Controllers;

public class EmailController : Controller
{
    private readonly EmailService _emailService;
    private readonly ILogger<EmailController> _logger;

    public EmailController(
        EmailService emailService,
        ILogger<EmailController> logger)
    {
        _emailService = emailService;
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
                    await _emailService.SendPasswordResetEmailAsync(toEmail, name, resetLink);
                    TempData["SuccessMessage"] = $"🔐 Şifre Sıfırlama şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                case "confirm":
                    var confirmLink = $"{baseUrl}/Account/ConfirmEmail?token=demo-confirm-token-abc456";
                    await _emailService.SendEmailConfirmationAsync(toEmail, name, confirmLink);
                    TempData["SuccessMessage"] = $"✉️ E-posta Onaylama şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                case "welcome":
                    await _emailService.SendWelcomeEmailAsync(toEmail, name, baseUrl);
                    TempData["SuccessMessage"] = $"🎉 Hoş Geldin şablonu başarıyla '{toEmail}' adresine iletildi.";
                    break;

                default:
                    await _emailService.SendEmailAsync(
                        toEmail,
                        "MailKit Test - E-Ticaret",
                        "Merhaba! E-posta altyapınız başarıyla çalışıyor.",
                        isHtml: false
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
