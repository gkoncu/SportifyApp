using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models.Attendance;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize]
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

    // GET: /Attendance/Today?classId=5
    [HttpGet]
    public async Task<IActionResult> Today(int classId)
    {
        if (classId <= 0) return BadRequest("classId gerekli.");

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>(ApiPath($"{ResourcePath}/students/{classId}"))
                       ?? new();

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

    // POST: /Attendance/Mark
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(AttendanceMarkPostModel model)
    {
        if (!ModelState.IsValid || model.ClassId <= 0)
        {
            TempData["Error"] = "Geçersiz form.";
            return RedirectToAction(nameof(Today), new { classId = model.ClassId });
        }

        var payload = new
        {
            classId = model.ClassId,
            dateUtc = model.DateUtc,
            presentIds = model.PresentIds ?? new List<int>()
        };

        var res = await Api.PostAsJsonAsync(ApiPath($"{ResourcePath}/mark"), payload);
        if (!res.IsSuccessStatusCode)
            TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
        else
            TempData["Success"] = "Yoklama kaydedildi.";

        return RedirectToAction(nameof(Today), new { classId = model.ClassId });
    }
}
