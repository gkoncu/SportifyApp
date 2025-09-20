using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Services;
using System.Security.Claims;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[AllowAnonymous]
public sealed class AccountController(IHttpClientFactory http) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
        => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = http.CreateClient("Api");

        var loginPayload = new
        {
            emailOrPhone = model.EmailOrPhone,
            password = model.Password
        };

        var response = await client.PostAsJsonAsync("/api/auth/login", loginPayload);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Geçersiz giriş bilgisi");
            return View(model);
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseBody);
        var token = doc.RootElement.GetProperty("token").GetString()!;

        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        var claims = jwt.Claims.Select(c => new Claim(c.Type == "role" ? ClaimTypes.Role : c.Type, c.Value)).ToList();

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        CookieService.StoreToken(HttpContext, token);

        return Redirect(model.ReturnUrl ?? "/Dashboard/Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete("access_token");
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]

    [HttpGet("/Account/AccessDenied")]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

}
