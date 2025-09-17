using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Attendance;
using System.Net.Http.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin,teacher")]
public sealed class AttendanceController : BaseController
{
    public AttendanceController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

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

        // API alias: GET /api/Attendance/students/{classId}
        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"/api/Attendance/students/{classId}")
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

    // POST: /Attendance/Mark  (form submit/JS fetch)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(AttendanceMarkPostModel model)
    {
        if (model.ClassId <= 0) return BadRequest("classId geçersiz.");

        // API: POST /api/Attendance/mark (JSON body)
        var payload = new
        {
            classId = model.ClassId,
            dateUtc = model.DateUtc,
            presentIds = model.PresentIds ?? new List<int>()
        };

        var res = await Api.PostAsJsonAsync("/api/Attendance/mark", payload);
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
            return RedirectToAction(nameof(Today), new { classId = model.ClassId });
        }

        TempData["Success"] = "Yoklama kaydedildi.";
        return RedirectToAction(nameof(Today), new { classId = model.ClassId });
    }
}
