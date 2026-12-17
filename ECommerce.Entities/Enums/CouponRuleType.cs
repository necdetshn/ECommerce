using System.ComponentModel;
using System.Data;

namespace ECommerce.Entities.Enums;

public enum CouponRuleType
{
    [Description("Kategori")]
    Category = 1,

    [Description("Satıcı")]
    Seller = 2,

    [Description("Kullanıcı")]
    User = 3,

    [Description("Ürün")]
    Product = 4,
}