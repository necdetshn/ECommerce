namespace ECommerce.WebUI.Middlewares;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // Her gelen HTTP isteğinde bu metot otomatik çalışır:
    public async Task InvokeAsync(HttpContext context)
    {
        if(context.User.Identity !=  null && context.User.Identity.IsAuthenticated)
        {
            await _next(context);
        }
        
    }
}


public static class AuthenticationMiddlewareExtensions
{
    // "this IApplicationBuilder app" sayesinde app. UseMyAuthentication() diye çağırabiliriz:
    public static IApplicationBuilder UseMyAuthentication(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuthenticationMiddleware>();
    }
}