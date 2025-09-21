using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Attendance;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class AttendanceController(IHttpClientFactory http, ILogger<AttendanceController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Attendance";

    public async Task<IActionResult> Index()
    {
        // TODO: teacher ise sadece kendi sınıflarını çek
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class") ?? new();
        return View(classes);
    }

    [HttpGet]
    public async Task<IActionResult> Today(int classId)
    {
        if (classId <= 0) return BadRequest("classId gerekli.");

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"{ResourcePath}/students/{classId}") ?? new();

        var vm = new AttendanceTodayVm
        {
            ClassId = classId,
            DateUtc = DateTime.UtcNow.Date,
            Students = students.Select(s => new AttendanceRowVm
            {
                StudentId = s.Id,
                DisplayName = s.DisplayName,
                Present = false
            }).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(AttendanceMarkPostModel model)
    {
        if (model.ClassId <= 0) return BadRequest("classId geçersiz.");

        var payload = new
        {
            classId = model.ClassId,
            dateUtc = model.DateUtc,
            presentIds = model.PresentIds ?? new List<int>()
        };

        var res = await Api.PostAsJsonAsync($"{ResourcePath}/mark", payload);
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
            return RedirectToAction(nameof(Today), new { classId = model.ClassId });
        }

        TempData["Success"] = "Yoklama kaydedildi.";
        return RedirectToAction(nameof(Today), new { classId = model.ClassId });
    }
}
