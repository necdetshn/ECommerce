using System.ComponentModel;

namespace ECommerce.Entities.Enums;

public enum PaymentMethod
{
    [Description("Kredi/Banka Kartı")]
    CreditOrDebitCard = 1,

    [Description("Kapıda Ödeme")]
    CashOnDelivery = 2,

    [Description("Bakiye Kullanımı")]
    Balance = 3,

    [Description("Kupon Kullanımı")]
    Coupon = 4,

    [Description("Bakiye ve Kupon Kullanımı")]
    BalanceAndCoupon = 5
}