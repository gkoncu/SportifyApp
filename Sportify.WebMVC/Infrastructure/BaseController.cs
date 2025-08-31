using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Infrastructure;

[Authorize]
public abstract class BaseController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    protected BaseController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    protected HttpClient Api => _httpClientFactory.CreateClient("AuthorizedClient");

    protected async Task<IActionResult> GetList<T>(string path)
    {
        try
        {
            var data = await Api.GetFromJsonAsync<List<T>>(path);
            return View(data ?? new());
        }
        catch (HttpRequestException ex)
        {
            return Problem($"API bağlantı hatası: {ex.Message}");
        }
    }

    protected async Task<IActionResult> GetOne<T>(string path)
    {
        try
        {
            var res = await Api.GetAsync(path);
            if (res.StatusCode == HttpStatusCode.NotFound) return NotFound();
            res.EnsureSuccessStatusCode();
            var data = await res.Content.ReadFromJsonAsync<T>();
            if (data is null) return NotFound();
            return View(data);
        }
        catch (HttpRequestException ex)
        {
            return Problem($"API hatası: {ex.Message}");
        }
    }

    protected async Task<IActionResult> PostJson<TModel>(string path, TModel model, string successRedirectAction)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var res = await Api.PostAsJsonAsync(path, model);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", $"API hata: {(int)res.StatusCode} {res.ReasonPhrase}");
                return View(model);
            }
            TempData["Success"] = "Kayıt oluşturuldu.";
            return RedirectToAction(successRedirectAction);
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", $"API bağlantı hatası: {ex.Message}");
            return View(model);
        }
    }

    protected async Task<IActionResult> PutJson<TModel>(string path, TModel model, string successRedirectAction)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var res = await Api.PutAsJsonAsync(path, model);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", $"API hata: {(int)res.StatusCode} {res.ReasonPhrase}");
                return View(model);
            }
            TempData["Success"] = "Kayıt güncellendi.";
            return RedirectToAction(successRedirectAction);
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", $"API bağlantı hatası: {ex.Message}");
            return View(model);
        }
    }

    protected async Task<IActionResult> DeleteItem(string path, string successRedirectAction)
    {
        try
        {
            var res = await Api.DeleteAsync(path);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = $"Silme başarısız: {(int)res.StatusCode} {res.ReasonPhrase}";
            else
                TempData["Success"] = "Kayıt silindi.";
        }
        catch (HttpRequestException ex)
        {
            TempData["Error"] = $"API bağlantı hatası: {ex.Message}";
        }
        return RedirectToAction(successRedirectAction);
    }
}
