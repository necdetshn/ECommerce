using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ECommerce.Entities.Concrete;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Business.Integrations.Payments;

public class IyzicoPaymentService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    public IyzicoPaymentService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    private string CreateAuthorization(string path, string json)
    {
        var apiKey = _configuration["Iyzico:ApiKey"] ?? throw new InvalidOperationException("Iyzico API anahtarı eksik.");

        var secretKey = _configuration["Iyzico:SecretKey"] ?? throw new InvalidOperationException("Iyzico gizli anahtarı eksik.");

        var time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var randomKey = $"{time}{RandomNumberGenerator.GetInt32(100000, 1000000)}";

        var hash = HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(secretKey),
            Encoding.UTF8.GetBytes(randomKey + path + json));

        var signature = Convert.ToHexString(hash).ToLowerInvariant();
        var text = $"apiKey:{apiKey}&randomKey:{randomKey}&signature:{signature}";
        return "IYZWSv2 " + Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
    }

    private static string PaymentJson(CheckoutCardInformation card, decimal totalPrice)
    {
        var expiry = card.CardExpire!.Split('/');

        var address = new
        {
            address = "Sandbox test adresi",
            contactName = "Test Musteri",
            city = "Istanbul",
            country = "Turkey"
        };

        var request = new
        {
            price = totalPrice,
            paidPrice = totalPrice,
            currency = "TRY",
            installment = 1,

            paymentCard = new
            {
                cardNumber = card.CardNumber,
                cardHolderName = card.CardHolder,
                expireMonth = expiry[0],
                expireYear = "20" + expiry[1],
                cvc = card.CardCvv
            },

            buyer = new
            {
                id = "1",
                name = "Iyzico",
                surname = "Test",
                identityNumber = "12345",
                email = "iyzico@test.com",
                gsmNumber = "+905350000000",
                registrationAddress = address.address,
                city = address.city,
                country = address.country
            },

            shippingAddress = address,
            billingAddress = address,

            basketItems = new[]
            {
                new
                {
                    id = "order-total",
                    name = "Sipariş toplamı",
                    category1 = "Sipariş",
                    itemType = "PHYSICAL",
                    price = totalPrice
                }
            }
        };

        return JsonSerializer.Serialize(request);
    }
    private static string RefundJson(int? paymentId, decimal totalPrice)
    {
        var request = new
        {
            paymentId = $"{paymentId}",
            price = totalPrice
        };

        return JsonSerializer.Serialize(request);
    }

    public async Task<string> CreatePaymentAsync(CheckoutCardInformation card, decimal totalPrice)
    {
        const string path = "/payment/auth";

        var json = PaymentJson(card, totalPrice);

        var authorization = CreateAuthorization(path, json);

        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        request.Headers.Add("Authorization", authorization);

        using var response = await _httpClient.SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> RefundPaymentAsync(CheckoutCardInformation card, decimal totalPrice, int? paymentId)
    {
        const string path = "/v2/payment/refund";

        var json = RefundJson(paymentId, totalPrice);

        var authorization = CreateAuthorization(path, json);

        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        request.Headers.Add("Authorization", authorization);

        using var response = await _httpClient.SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    } 
}
