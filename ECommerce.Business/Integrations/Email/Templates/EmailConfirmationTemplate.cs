using System.Net;

namespace ECommerce.Business.Integrations.Email.Templates;

public static class EmailConfirmationTemplate
{
    public const string Subject = "E-posta Adresinizi Doğrulayın - E-Ticaret";

    public static string Create(string userName, string confirmLink)
    {
        var encodedName = WebUtility.HtmlEncode(userName);
        var encodedLink = BaseEmailTemplate.EncodeLink(confirmLink);
        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 64px; height: 64px; line-height: 64px; border-radius: 50%; background: #e0e7ff; font-size: 30px;">
                    ✉️
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">E-posta Adresinizi Doğrulayın</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">Hesabınızı güvenceye alın ve aktif edin</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{encodedName}}</strong>,
            </p>
            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 24px 0;">
                E-Ticaret ailesine hoş geldiniz! Hesabınızın güvenliğini sağlamak ve siparişlerinizle ilgili tüm güncellemeleri alabilmek için lütfen e-posta adresinizi doğrulayın:
            </p>

            <div style="text-align: center; margin: 32px 0;">
                <a href="{{encodedLink}}" style="display: inline-block; background: #10b981; color: #ffffff; text-decoration: none; padding: 14px 36px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(16, 185, 129, 0.25);">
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
                <a href="{{encodedLink}}" style="color: #10b981; word-break: break-all;">{{encodedLink}}</a>
            </p>
        """;

        return BaseEmailTemplate.Create(Subject, content);
    }
}
