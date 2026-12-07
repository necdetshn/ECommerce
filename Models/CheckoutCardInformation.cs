namespace dotnet_Eticaret.Models;

public class CheckoutCardInformation
{
    public string? Number { get; set; }
    public string? Holder { get; set; }
    public string? Expire { get; set; }
    public string? Cvv { get; set; }
    public bool Use3DSecure { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public bool? IsSuccessful { get; set; }
}
