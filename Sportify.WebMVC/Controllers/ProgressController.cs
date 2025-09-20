using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class ProgressController(IHttpClientFactory http)
    : BaseController(http)
{
    private const string ResourcePath = "/api/Progress";
    private const string UsersPath = "/api/User/students";

    public async Task<IActionResult> Index()
    {
        var progresses = await Api.GetFromJsonAsync<List<ProgressViewModel>>(ResourcePath) ?? new();
        return View(progresses);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new ProgressCreateEditViewModel { Date = DateTime.Today };
        await PopulateStudents(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProgressCreateEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateStudents(vm);
            return View(vm);
        }

        var toCreate = new
        {
            userId = vm.UserId,
            date = vm.Date,
            heightCm = vm.HeightCm,
            weightKg = vm.WeightKg,
            bmi = vm.Bmi,
            wingspanCm = vm.WingspanCm,
            jumpHorizontalCm = vm.JumpHorizontalCm,
            jumpVerticalCm = vm.JumpVerticalCm,
            sitReachCm = vm.SitReachCm,
            speed20mSec = vm.Speed20mSec
        };

        var res = await Api.PostAsJsonAsync(ResourcePath, toCreate);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : BadRequest();
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dto = await Api.GetFromJsonAsync<ProgressViewModel>($"{ResourcePath}/{id}");
        if (dto is null) return NotFound();

        var vm = new ProgressCreateEditViewModel
        {
            Id = dto.Id,
            UserId = dto.UserId,
            Date = dto.Date,
            HeightCm = dto.HeightCm,
            WeightKg = dto.WeightKg,
            Bmi = dto.Bmi,
            WingspanCm = dto.WingspanCm,
            JumpHorizontalCm = dto.JumpHorizontalCm,
            JumpVerticalCm = dto.JumpVerticalCm,
            SitReachCm = dto.SitReachCm,
            Speed20mSec = dto.Speed20mSec
        };
        await PopulateStudents(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProgressCreateEditViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateStudents(vm);
            return View(vm);
        }

        var toUpdate = new
        {
            id = vm.Id,
            userId = vm.UserId,
            date = vm.Date,
            heightCm = vm.HeightCm,
            weightKg = vm.WeightKg,
            bmi = vm.Bmi,
            wingspanCm = vm.WingspanCm,
            jumpHorizontalCm = vm.JumpHorizontalCm,
            jumpVerticalCm = vm.JumpVerticalCm,
            sitReachCm = vm.SitReachCm,
            speed20mSec = vm.Speed20mSec
        };

        var res = await Api.PutAsJsonAsync($"{ResourcePath}/{id}", toUpdate);
        return res.IsSuccessStatusCode ? RedirectToAction(nameof(Index)) : BadRequest();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await Api.DeleteAsync($"{ResourcePath}/{id}");
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateStudents(ProgressCreateEditViewModel vm)
    {
        var students = await Api.GetFromJsonAsync<List<UserSelectionItem>>(UsersPath) ?? new();
        vm.Students = students
            .Select(u => new SelectListItem(u.FullName, u.Id.ToString()))
            .ToList();
    }
}
