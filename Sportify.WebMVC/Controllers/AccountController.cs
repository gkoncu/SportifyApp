using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Models;
using System.Security.Claims;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[AllowAnonymous]
[Controller]
[Route("[controller]/[action]")]
public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public AccountController(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient();

        var loginPayload = new
        {
            emailOrPhone = model.EmailOrPhone,
            password = model.Password
        };

        var response = await client.PostAsJsonAsync($"{_config["ApiBaseUrl"]}/api/auth/login", loginPayload);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Geçersiz giriş bilgisi");
            return View(model);
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        var authData = JsonDocument.Parse(responseBody).RootElement;
        var token = authData.GetProperty("token").GetString()!;

        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var claims = jwt.Claims.Select(c =>
        {
            var type = c.Type == "role" ? ClaimTypes.Role : c.Type;
            return new Claim(type, c.Value);
        }).ToList();

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        HttpContext.Session.SetString("jwtToken", token);

        return Redirect(model.ReturnUrl ?? "/Dashboard/Index");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
