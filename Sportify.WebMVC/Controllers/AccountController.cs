using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Services;
using System.Security.Claims;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize]
public sealed class AccountController(IHttpClientFactory http, ILogger<DashboardController> logger) : BaseController(http, logger)
{
    private const string AccountsApi = "/api/Accounts";

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
        => View(new LoginViewModel { ReturnUrl = returnUrl });

    [AllowAnonymous]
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

    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken ct)
    {
        var dto = await Api.GetFromJsonAsync<AccountProfileVm>($"{AccountsApi}/me", ct);
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(CancellationToken ct)
    {
        var me = await Api.GetFromJsonAsync<AccountProfileVm>($"{AccountsApi}/me", ct);
        if (me is null) return NotFound();

        var vm = new EditAccountProfileVm
        {
            Id = me.Id,
            FirstName = me.FirstName ?? "",
            LastName = me.LastName ?? "",
            PhoneNumber = me.PhoneNumber,
            PhotoUrl = me.PhotoUrl
        };
        return View(vm);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditAccountProfileVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);

        var body = new
        {
            firstName = vm.FirstName,
            lastName = vm.LastName,
            phoneNumber = vm.PhoneNumber,
            photoUrl = vm.PhotoUrl
        };

        var resp = await Api.PutAsJsonAsync($"{AccountsApi}/{vm.Id}/profile", body, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            ModelState.AddModelError(string.Empty, $"Güncelleme başarısız: {err}");
            return View(vm);
        }
        return RedirectToAction(nameof(Profile));
    }

}
