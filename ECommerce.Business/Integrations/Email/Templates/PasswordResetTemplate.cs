using System.Net;

namespace ECommerce.Business.Integrations.Email.Templates;

public static class PasswordResetTemplate
{
    public const string Subject = "Şifre Sıfırlama Talebi - E-Ticaret";
    public static string Create(string userName, string resetLink, int passwordResetMinutes)
    {
        var encodedName = WebUtility.HtmlEncode(userName);
        var encodedLink = BaseEmailTemplate.EncodeLink(resetLink);
        var content = $$"""
            <div style="text-align: center; margin-bottom: 24px;">
                <div style="display: inline-block; width: 64px; height: 64px; line-height: 64px; border-radius: 50%; background: #fee2e2; font-size: 30px;">
                    🔐
                </div>
                <h2 style="color: #1e293b; font-size: 22px; font-weight: 700; margin: 16px 0 8px 0;">Şifre Sıfırlama Talebi</h2>
                <p style="color: #64748b; font-size: 14px; margin: 0;">Hesabınız için yeni bir şifre belirleyin</p>
            </div>

            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 16px 0;">
                Merhaba <strong>{{encodedName}}</strong>,
            </p>
            <p style="color: #334155; font-size: 15px; line-height: 1.6; margin: 0 0 24px 0;">
                Hesabınız için bir şifre sıfırlama talebinde bulundunuz. Yeni şifrenizi güvenli bir şekilde belirlemek için lütfen aşağıdaki butona tıklayın:
            </p>

            <div style="text-align: center; margin: 32px 0;">
                <a href="{{encodedLink}}" style="display: inline-block; background: #2563eb; color: #ffffff; text-decoration: none; padding: 14px 36px; font-size: 15px; font-weight: 600; border-radius: 8px; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25);">
                    Şifremi Sıfırla &rarr;
                </a>
            </div>

            <div style="background: #fffbeb; border: 1px solid #fef3c7; border-left: 4px solid #f59e0b; border-radius: 6px; padding: 14px 16px; margin: 24px 0;">
                <p style="color: #92400e; font-size: 13px; line-height: 1.5; margin: 0;">
                    ⚠️ <strong>Önemli Güvenlik Notu:</strong> Bu talebi siz yapmadıysanız lütfen bu e-postayı dikkate almayınız. Mevcut şifreniz değişmeyecektir. Bu bağlantı güvenlik nedeniyle <strong>{{passwordResetMinutes}} dakika</strong> boyunca geçerlidir.
                </p>
            </div>

            <p style="color: #64748b; font-size: 12px; line-height: 1.5; margin: 20px 0 0 0;">
                Buton çalışmıyorsa aşağıdaki bağlantıyı tarayıcınızın adres çubuğuna yapıştırabilirsiniz:<br/>
                <a href="{{encodedLink}}" style="color: #2563eb; word-break: break-all;">{{encodedLink}}</a>
            </p>
        """;

        return BaseEmailTemplate.Create(Subject, content);
    }
}
