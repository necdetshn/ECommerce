using System.Net;

namespace ECommerce.Business.Integrations.Email.Templates;

public static class WelcomeEmailTemplate
{
    public const string Subject = "Aramıza Hoş Geldiniz! 🎉 - E-Ticaret";

    public static string Create(string userName, string shopUrl)
    {
        var encodedName = WebUtility.HtmlEncode(userName);
        var encodedLink = BaseEmailTemplate.EncodeLink(shopUrl);
        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 68px; height: 68px; line-height: 68px; border-radius: 50%; background: #dbeafe; font-size: 32px;">
                    🎉
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">Aramıza Hoş Geldiniz!</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">E-Ticaret ailesine katıldığınız için çok mutluyuz</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{encodedName}}</strong>,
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
                <a href="{{encodedLink}}" style="display: inline-block; background: #2563eb; color: #ffffff; text-decoration: none; padding: 14px 40px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25);">
                    Alışverişe Başla &rarr;
                </a>
            </div>

            <div style="background: #eff6ff; border: 1px solid #dbeafe; border-radius: 8px; padding: 14px 18px; text-align: center; margin: 20px 0;">
                <span style="color: #1e40af; font-size: 13px; font-weight: 600;">
                    🎁 İlk Alışverişinize Özel %20 İndirim Fırsatını Kaçırmayın!
                </span>
            </div>
        """;

        return BaseEmailTemplate.Create(Subject, content);
    }
}
