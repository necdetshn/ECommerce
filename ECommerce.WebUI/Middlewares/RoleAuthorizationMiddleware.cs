namespace ECommerce.WebUI.Middlewares;

public class RoleAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    public RoleAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // Her gelen HTTP isteğinde bu metot otomatik çalışır:
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";
        var user = context.User;

        // 2. STATİK DOSYALARI DOKUNMADAN GEÇİR (CSS, JS, Resimler vb.):
        if (path.StartsWith("/image") 
            || path.StartsWith("/css") 
            || path.StartsWith("/js") 
            || path.StartsWith("/lib") 
            || path.StartsWith("/favicon") 
            || path.EndsWith(".css") 
            || path.EndsWith(".js") 
            || path.EndsWith(".png") 
            || path.EndsWith(".jpg") 
            || path.EndsWith(".jpeg") 
            || path.EndsWith(".svg") 
            || path.EndsWith(".ico")
            || path.EndsWith(".webp"))
        {
            await _next(context); // Kontrol etmeden hemen geçir
            return;
        }

        // 3. HERKESE AÇIK ACCOUNT SAYFALARINI GEÇİR (Sonsuz döngüyü engeller):
        if (path.StartsWith("/account/accessdenied")
            || path.StartsWith("/account/logout")
            || path.StartsWith("/account/login")
            || path.StartsWith("/account/signup")
            || path.StartsWith("/account/confirmemail")
            || path.StartsWith("/account/resendconfirmation")
            || path.StartsWith("/account/forgotpassword")
            || path.StartsWith("/account/resetpassword"))
        {
            await _next(context); // Giriş yapmamış olsa bile bu sayfaları açabilsin
            return; 
        }

        if (path.StartsWith("/management"))
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Response.Redirect("/Account/LogIn?returnUrl=" + Uri.EscapeDataString(path));
                return;
            }

            if (!user.IsInRole("Admin") && !user.IsInRole("Seller") && !user.IsInRole("Courier"))
            {
                context.Response.Redirect("/Account/AccessDenied");
                return;
            }

            if ((path.StartsWith("/management/user") || path.StartsWith("/management/role")) && !user.IsInRole("Admin"))
            {
                context.Response.Redirect("/Account/AccessDenied");
                return;
            }

            if (path.StartsWith("/management/courier") && !user.IsInRole("Courier") && !user.IsInRole("Admin"))
            {
                context.Response.Redirect("/Account/AccessDenied");
                return;
            }
        }

        if (path.StartsWith("/order"))
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Response.Redirect("/Account/LogIn?returnUrl=" + Uri.EscapeDataString(path));
                return;
            }
        }

        if (path.StartsWith("/email"))
        {
            if (user.Identity?.IsAuthenticated != true || !user.IsInRole("Admin"))
            {
                context.Response.Redirect("/Account/AccessDenied");
                return;
            }
        }

        if (path.StartsWith("/account"))
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Response.Redirect("/Account/LogIn?returnUrl=" + Uri.EscapeDataString(path));
                return;
            }
        }

        if (path.StartsWith("/home/wallettransactions"))
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Response.Redirect("/Account/LogIn?returnUrl=" + Uri.EscapeDataString(path));
                return;
            }
        }

        if (path.StartsWith("/cart/checkout"))
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                context.Response.Redirect("/Account/LogIn?returnUrl=" + Uri.EscapeDataString(path));
                return;
            }
        }
        
        await _next(context);
    }
}


public static class RoleAuthorizationMiddlewareExtensions
{
    // "this IApplicationBuilder app" sayesinde app.UseRoleAuthorization() diye çağırabiliriz:
    public static IApplicationBuilder UseRoleAuthorization(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RoleAuthorizationMiddleware>();
    }
}