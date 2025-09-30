using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Helpers;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public sealed class UsersController(IHttpClientFactory http, ILogger<UsersController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/User";
    private const string ClassPath = "/api/Class";

    [HttpGet]
    public async Task<IActionResult> ChangeClass(int id)
    {
        var studentRes = await Api.GetAsync($"{ResourcePath}/{id}");
        if (!studentRes.IsSuccessStatusCode) return NotFound();

        var studentJson = await studentRes.Content.ReadAsStringAsync();
        var student = JsonSerializer.Deserialize<UserDetailResponse>(studentJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var classRes = await Api.GetAsync(ClassPath);
        var classJson = await classRes.Content.ReadAsStringAsync();
        var classList = JsonSerializer.Deserialize<List<ClassSelectionItem>>(classJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var model = new ChangeClassViewModel
        {
            StudentId = student.Id,
            StudentName = student.StudentName,
            SelectedClassId = student.ClassId,
            ClassList = classList.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeClass(ChangeClassViewModel model)
    {
        var response = await Api.PutAsync(
            $"{ResourcePath}/{model.StudentId}/assign-class/{model.SelectedClassId}",
            null);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Sınıf değiştirilemedi.");
            return View(model);
        }

        return RedirectToAction("Index","Students");
    }
}
