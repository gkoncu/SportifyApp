using System;
using System.Net.Http;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Sportify.WebMVC.Services; // AuthHeaderHandler burada olmalı

var builder = WebApplication.CreateBuilder(args);

// -------------------- Serilog --------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) // appsettings(.*).json içindeki "Serilog" bölümünü okur
    .CreateLogger();
builder.Host.UseSerilog();

// -------------------- Services --------------------
builder.Services.AddProblemDetails();

// MVC + FluentValidation (projede validator'lar varsa otomatik yükler)
builder.Services.AddControllersWithViews();

builder.Services
    .AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddHttpContextAccessor();

// Cookie Authentication (JWT'yi cookie'de taşıyan yaklaşım için)
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "sportify_auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.Cookie.SameSite = SameSiteMode.Lax;          // Dış yönlendirme akışlarına göre Lax/Strict seçebilirsin
        o.SlidingExpiration = true;
        o.ExpireTimeSpan = TimeSpan.FromMinutes(60);   // API JWT süresi ile uyumlu tut
        o.LoginPath = "/Account/Login";
        o.LogoutPath = "/Account/Logout";
        o.AccessDeniedPath = "/Account/AccessDenied";
    });

// API HttpClient (+ Authorization header için handler)
builder.Services.AddTransient<AuthHeaderHandler>();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]; // appsettings.json -> "ApiBaseUrl": "https://localhost:7240/"
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    // Geliştirmede unutulursa makul bir varsayılan verelim
    apiBaseUrl = "https://localhost:7240/";
}

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(100);
    client.DefaultRequestHeaders.ConnectionClose = false;
})
.AddHttpMessageHandler<AuthHeaderHandler>();

var app = builder.Build();

// -------------------- Pipeline --------------------
// Global exception → RFC7807 ProblemDetails
// NOT: Önceden bir custom ExceptionHandlingMiddleware kullanıyorsan kaldır.
app.UseExceptionHandler();

app.UseSerilogRequestLogging(opts =>
{
    opts.EnrichDiagnosticContext = (diagCtx, httpCtx) =>
    {
        diagCtx.Set("UserName", httpCtx.User?.Identity?.Name ?? "anonymous");
        diagCtx.Set("ClientIP", httpCtx.Connection.RemoteIpAddress?.ToString());
        diagCtx.Set("Path", httpCtx.Request.Path);
    };
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
