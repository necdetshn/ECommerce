using System.ComponentModel;

namespace ECommerce.Entities.Enums;

public enum OrderStatus
{
    [Description("Sipariş Alındı")]
    Received = 1,

    [Description("Hazırlanıyor")]
    Preparing = 2,

    [Description("Kargoya Hazır")]
    ReadyForShipment = 3,

    [Description("Kargo Alındı")]
    Shipped = 4,

    [Description("Teslim Edildi")]
    Delivered = 5,

    [Description("İptal Edildi")]
    Cancelled = 6
}