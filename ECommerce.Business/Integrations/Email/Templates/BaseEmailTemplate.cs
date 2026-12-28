using System.Net;

namespace ECommerce.Business.Integrations.Email.Templates;

internal static class BaseEmailTemplate
{
    internal static string EncodeLink(string link)
    {
        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            throw new ArgumentException("Geçerli bir HTTP veya HTTPS bağlantısı gerekli.", nameof(link));

        return WebUtility.HtmlEncode(link);
    }

    internal static string Create(string title, string bodyContent)
    {
        var year = DateTime.UtcNow.Year;
        return $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>{{WebUtility.HtmlEncode(title)}}</title>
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
