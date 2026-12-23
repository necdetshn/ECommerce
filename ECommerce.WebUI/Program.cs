using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interceptors;
using ECommerce.DataAccess.Interfaces;
using ECommerce.Integrations.Email.Smtp;
using ECommerce.Integrations.Payments.Iyzico;
using ECommerce.WebUI.Middlewares;
using ECommerce.WebUI.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Session için bellek servisi
builder.Services.AddDistributedMemoryCache();

// Session ayarları
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(7);
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    options.Cookie.IsEssential = true;
});

// Dependency Injection(Bağımlılık enjeksiyonu) 
// Scoped => istek geldi new'lenir istek cevaplanır new'lenen nesne silinir 
// Transient => yapıcı constructor metodlarında her çağırıldığında new'lenir 
// Singleton => proje boyunca sadece bir kez nesne üretilir hep o kullanılır 
// builder.Services.AddScoped<ProductService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped<AuditInterceptor>();
builder.Services.AddScoped<SoftDeleteInterceptor>();

builder.Services.AddDbContext<DataContext>((services, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    // options.UseSqlite(connectionString);
    options.UseSqlServer(connectionString);

    var auditInterceptor = services.GetRequiredService<AuditInterceptor>();
    var softDeleteInterceptor = services.GetRequiredService<SoftDeleteInterceptor>();

    options.AddInterceptors(auditInterceptor, softDeleteInterceptor);
});

// Email Servis
builder.Services.AddScoped<EmailService>();

builder.Services.AddHttpClient<IyzicoPaymentService>(client =>
{
    var baseUrl = builder.Configuration["Iyzico:BaseUrl"] ?? throw new InvalidOperationException("Iyzico:BaseUrl ayarı eksik.");

    client.BaseAddress = new Uri(baseUrl);
});

// Cookie Kimlik Doğrulama Servisi
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/LogIn";               // Giriş yapmamışsa yönlendirilecek sayfa
    options.LogoutPath = "/Account/LogOut";
    options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi yetersizse (örn: Admin değilse) yönlendirilecek sayfa
    options.Cookie.Name = "EticaretAuthCookie";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);      // Çerezin (oturumun) ömrü
    options.SlidingExpiration = true;                   // Kullanıcı sitede işlem yaptıkça süreyi uzatır
});

var app = builder.Build();

app.UseRequestLocalization("tr-TR");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Önce Authentication (Kimlik Doğrulama), sonra Authorization (Yetkilendirme)
app.UseAuthentication();
// app.UseMyAuthentication();

// app.UseAuthorization();
// app.UseMiddleware<ECommerce.WebUI.Middlewares.RoleAuthorizationMiddleware>();
app.UseRoleAuthorization();

app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
