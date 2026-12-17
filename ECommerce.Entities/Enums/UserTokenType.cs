using System.ComponentModel;

namespace ECommerce.Entities.Enums;

public enum UserTokenType
{
    [Description("E-posta Doğrulama")]
    EmailConfirmation = 1,

    [Description("Şifre Sıfırlama")]
    PasswordReset = 2
}