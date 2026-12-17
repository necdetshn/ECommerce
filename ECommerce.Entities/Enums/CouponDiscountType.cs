using System.ComponentModel;

namespace ECommerce.Entities.Enums;

public enum CouponDiscountType
{
    [Description("Yüzdelik İndirim (%)")]
    Percentage = 1,

    [Description("Sabit Tutar İndirimi (TL)")]
    FixedAmount = 2
}