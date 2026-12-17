using System.ComponentModel;

namespace ECommerce.Entities.Enums;

public enum WalletTransactionType
{
    [Description("Yeni Üye Hoş Geldin Bakiyesi")]
    WelcomeBonus = 1,

    [Description("Siparişte Bakiye Kullanımı")]
    Payment = 2,

    [Description("Sipariş İadesi")]
    Refund = 3,

    [Description("Bonus Bakiyesi")]
    Bonus = 4,

    [Description("Bakiye Düzeltmesi")]
    Adjustment = 5
}