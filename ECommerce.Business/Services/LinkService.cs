using ECommerce.Business.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Business.Services;

public class LinkService
{
    private readonly string _baseUrl;
    public LinkService(IOptionsSnapshot<SiteSettings> siteSetting)
    {
        _baseUrl = siteSetting.Value.BaseUrl.TrimEnd('/');
    }
    public string GetEmailConfirmationLink(string token)
    {
        return $"{_baseUrl}/Account/ConfirmEmail?token={Uri.EscapeDataString(token)}";
    }
    public string GetPasswordResetLink(string token)
    {
        return $"{_baseUrl}/Account/PasswordReset?token={Uri.EscapeDataString(token)}";
    }

    public string GetHomePageLink()
    {
        return _baseUrl;
    }
}