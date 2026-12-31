using ECommerce.DataAccess.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace ECommerce.DataAccess.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userId, out var id) ? id : null;
        }
    }

    public IReadOnlyList<string> Roles
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user is null)
                return [];

            return user.Identities
                .Where(identity => identity.IsAuthenticated)
                .SelectMany(identity => identity.FindAll(identity.RoleClaimType))
                .Select(claim => claim.Value)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }
    }

    public string? IpAddress 
        =>_httpContextAccessor.HttpContext?
            .Connection.RemoteIpAddress?.ToString();

    public string? UserAgent 
        =>_httpContextAccessor.HttpContext?
            .Request.Headers.UserAgent.FirstOrDefault();
}