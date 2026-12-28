using ECommerce.Business.Integrations.Email;
using ECommerce.Business.Services;
using ECommerce.Business.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Business.Extensions;

public static class BusinessServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {
        // Token Settings
        services.AddOptions<TokenSettings>()
            .BindConfiguration(nameof(TokenSettings))
            .Validate(x => x.EmailConfirmationHours > 0)
            .Validate(x => x.PasswordResetMinutes > 0)
            .ValidateOnStart();

        // Smtp Settings
        services.AddOptions<SmtpSettings>()
            .BindConfiguration("Smtp")
            .Validate(x => !string.IsNullOrWhiteSpace(x.Host))
            .Validate(x => x.Port is > 0 and <= 65535)
            .Validate(x => !string.IsNullOrWhiteSpace(x.Username))
            .Validate(x => !string.IsNullOrWhiteSpace(x.Password))
            .Validate(x => !string.IsNullOrWhiteSpace(x.FromEmail))
            .ValidateOnStart();

        // Integrations
        services.AddScoped<IEmailService, EmailService>();

        // Services
        services.AddScoped<AccountServis>();
        services.AddScoped<CartService>();

        return services;
    }
}