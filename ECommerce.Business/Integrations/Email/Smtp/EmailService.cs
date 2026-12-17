using System.Text.RegularExpressions;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Integrations.Email.Smtp;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
    {
        var host = _configuration["Smtp:Host"]!;
        var port = _configuration.GetValue<int>("Smtp:Port");
        var username = _configuration["Smtp:Username"]!;
        var password = _configuration["Smtp:Password"]!;
        var fromEmail = _configuration["Smtp:FromEmail"]!;
        var fromName = _configuration["Smtp:FromName"] ?? "E-Commerce";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(fromName, fromEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var builder = new BodyBuilder();
        if (isHtml)
        {
            builder.HtmlBody = body;
            builder.TextBody = Regex.Replace(body, "<.*?>", string.Empty);
        }
        else
        {
            builder.TextBody = body;
        }

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
    {
        var subject = "Şifre Sıfırlama Talebi - E-Ticaret";

        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 64px; height: 64px; line-height: 64px; border-radius: 50%; background: #fee2e2; font-size: 30px;">
                    🔐
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">Şifre Sıfırlama Talebi</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">Hesabınız için yeni bir şifre belirleyin</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{userName}}</strong>,
            </p>
            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 24px 0;">
                Hesabınız için bir şifre sıfırlama talebinde bulundunuz. Yeni şifrenizi güvenli bir şekilde belirlemek için lütfen aşağıdaki butona tıklayın:
            </p>

            <div style="text-align: center; margin: 32px 0;">
                <a href="{{resetLink}}" style="display: inline-block; background: #2563eb; color: #ffffff; text-decoration: none; padding: 14px 36px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25);">
                    Şifremi Sıfırla &rarr;
                </a>
            </div>

            <div style="background: #fffbeb; border: 1px solid #fef3c7; border-left: 4px solid #f59e0b; border-radius: 6px; padding: 14px 16px; margin: 24px 0;">
                <p style="color: #92400e; font-size: 13px; line-height: 1.5; margin: 0;">
                    ⚠️ <strong>Önemli Güvenlik Notu:</strong> Bu talebi siz yapmadıysanız lütfen bu e-postayı dikkate almayınız. Mevcut şifreniz değişmeyecektir. Bu bağlantı güvenlik nedeniyle <strong>60 dakika</strong> boyunca geçerlidir.
                </p>
            </div>

            <p style="color: #64748b; font-size: 12px; line-height: 1.5; margin: 20px 0 0 0;">
                Buton çalışmıyorsa aşağıdaki bağlantıyı tarayıcınızın adres çubuğuna yapıştırabilirsiniz:<br/>
                <a href="{{resetLink}}" style="color: #2563eb; word-break: break-all;">{{resetLink}}</a>
            </p>
        """;

        var html = GetBaseEmailTemplate(subject, content);
        await SendEmailAsync(toEmail, subject, html, isHtml: true);
    }

    public async Task SendEmailConfirmationAsync(string toEmail, string userName, string confirmLink)
    {
        var subject = "E-posta Adresinizi Doğrulayın - E-Ticaret";

        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 64px; height: 64px; line-height: 64px; border-radius: 50%; background: #e0e7ff; font-size: 30px;">
                    ✉️
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">E-posta Adresinizi Doğrulayın</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">Hesabınızı güvenceye alın ve aktif edin</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{userName}}</strong>,
            </p>
            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 24px 0;">
                E-Ticaret ailesine hoş geldiniz! Hesabınızın güvenliğini sağlamak ve siparişlerinizle ilgili tüm güncellemeleri alabilmek için lütfen e-posta adresinizi doğrulayın:
            </p>

            <div style="text-align: center; margin: 32px 0;">
                <a href="{{confirmLink}}" style="display: inline-block; background: #10b981; color: #ffffff; text-decoration: none; padding: 14px 36px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(16, 185, 129, 0.25);">
                    E-postamı Doğrula &rarr;
                </a>
            </div>

            <div style="background: #f0fdf4; border: 1px solid #dcfce7; border-left: 4px solid #10b981; border-radius: 6px; padding: 14px 16px; margin: 24px 0;">
                <p style="color: #166534; font-size: 13px; line-height: 1.5; margin: 0;">
                    💡 <strong>Faydalı Bilgi:</strong> E-posta adresinizi doğruladığınızda sipariş takibi, kargo bildirimleri ve hesabınıza özel fırsat kuponları otomatik olarak tanımlanacaktır.
                </p>
            </div>

            <p style="color: #64748b; font-size: 12px; line-height: 1.5; margin: 20px 0 0 0;">
                Butona tıklayamıyorsanız aşağıdaki linki kopyalayıp tarayıcınızda açabilirsiniz:<br/>
                <a href="{{confirmLink}}" style="color: #10b981; word-break: break-all;">{{confirmLink}}</a>
            </p>
        """;

        var html = GetBaseEmailTemplate(subject, content);
        await SendEmailAsync(toEmail, subject, html, isHtml: true);
    }


    public async Task SendWelcomeEmailAsync(string toEmail, string userName, string? shoppingUrl = null)
    {
        var subject = "Aramıza Hoş Geldiniz! 🎉 - E-Ticaret";
        var shopUrl = shoppingUrl ?? "https://localhost:7228/";

        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 68px; height: 68px; line-height: 68px; border-radius: 50%; background: #dbeafe; font-size: 32px;">
                    🎉
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">Aramıza Hoş Geldiniz!</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">E-Ticaret ailesine katıldığınız için çok mutluyuz</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{userName}}</strong>,
            </p>
            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 24px 0;">
                Hesabınız başarıyla oluşturuldu! Artık binlerce kaliteli ürünü en uygun fiyatlarla keşfedebilir, güvenli ve keyifli bir alışveriş deneyiminin tadını çıkarabilirsiniz.
            </p>

            <!-- Özellikler / Avantajlar Grid -->
            <div style="background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; padding: 20px; margin: 24px 0;">
                <table width="100%" cellpadding="0" cellspacing="0" style="border-collapse: collapse;">
                    <tr>
                        <td width="33%" style="text-align: center; padding: 8px;">
                            <div style="font-size: 24px; margin-bottom: 6px;">🚚</div>
                            <strong style="display: block; font-size: 13px; color: #1e293b;">Hızlı Kargo</strong>
                            <small style="font-size: 11px; color: #64748b;">Aynı gün gönderim</small>
                        </td>
                        <td width="33%" style="text-align: center; padding: 8px; border-left: 1px solid #e2e8f0; border-right: 1px solid #e2e8f0;">
                            <div style="font-size: 24px; margin-bottom: 6px;">🛡️</div>
                            <strong style="display: block; font-size: 13px; color: #1e293b;">%100 Güvenli</strong>
                            <small style="font-size: 11px; color: #64748b;">256-bit SSL ödeme</small>
                        </td>
                        <td width="33%" style="text-align: center; padding: 8px;">
                            <div style="font-size: 24px; margin-bottom: 6px;">🔄</div>
                            <strong style="display: block; font-size: 13px; color: #1e293b;">Kolay İade</strong>
                            <small style="font-size: 11px; color: #64748b;">14 gün koşulsuz iade</small>
                        </td>
                    </tr>
                </table>
            </div>

            <div style="text-align: center; margin: 32px 0;">
                <a href="{{shopUrl}}" style="display: inline-block; background: #2563eb; color: #ffffff; text-decoration: none; padding: 14px 40px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25);">
                    Alışverişe Başla &rarr;
                </a>
            </div>

            <div style="background: #eff6ff; border: 1px solid #dbeafe; border-radius: 8px; padding: 14px 18px; text-align: center; margin: 20px 0;">
                <span style="color: #1e40af; font-size: 13px; font-weight: 600;">
                    🎁 İlk Alışverişinize Özel %20 İndirim Fırsatını Kaçırmayın!
                </span>
            </div>
        """;

        var html = GetBaseEmailTemplate(subject, content);
        await SendEmailAsync(toEmail, subject, html, isHtml: true);
    }

    private string GetBaseEmailTemplate(string title, string bodyContent)
    {
        var year = DateTime.Now.Year;

        return $$"""
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>{{title}}</title>
</head>
<body style="margin: 0; padding: 0; background-color: #f1f5f9; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #334155;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color: #f1f5f9; padding: 30px 10px;">
        <tr>
            <td align="center">
                <!-- Ana E-posta Kartı -->
                <table width="100%" cellpadding="0" cellspacing="0" style="max-width: 580px; background-color: #ffffff; border-radius: 14px; overflow: hidden; box-shadow: 0 4px 20px rgba(0, 0, 0, 0.06);">
                    
                    <!-- Header (Logo & Başlık) -->
                    <tr>
                        <td style="background: linear-gradient(135deg, #1e3a8a 0%, #2563eb 100%); padding: 28px 30px; text-align: center;">
                            <h1 style="color: #ffffff; font-size: 24px; font-weight: 800; margin: 0; letter-spacing: -0.5px;">
                                🛍️ E-Ticaret
                            </h1>
                            <p style="color: #bfdbfe; font-size: 12px; margin: 6px 0 0 0; text-transform: uppercase; letter-spacing: 1px;">
                                Güvenli & Hızlı Online Alışveriş
                            </p>
                        </td>
                    </tr>

                    <!-- İçerik Alanı -->
                    <tr>
                        <td style="padding: 36px 32px;">
                            {{bodyContent}}
                        </td>
                    </tr>

                    <!-- Footer -->
                    <tr>
                        <td style="background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 24px 30px; text-align: center;">
                            <p style="color: #64748b; font-size: 12px; line-height: 1.6; margin: 0 0 8px 0;">
                                Bu e-posta <strong>E-Ticaret</strong> sistemi tarafından otomatik olarak gönderilmiştir.
                            </p>
                            <p style="color: #94a3b8; font-size: 11px; margin: 0;">
                                &copy; {{year}} E-Ticaret Platformu. Tüm hakları saklıdır.
                            </p>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
    </table>
</body>
</html>
""";
    }
}
