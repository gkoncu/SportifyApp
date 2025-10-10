using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Attendance;
using System.Net.Http.Json;
using Sportify.Shared.Constants;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class AttendanceController(IHttpClientFactory http, ILogger<AttendanceController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Attendance";

    private sealed class ApiEventAttendanceDto
    {
        public int EventId { get; set; }
        public int? ClassId { get; set; }
        public DateTime EventDateUtc { get; set; }
        public string? EventTitle { get; set; }
        public bool IsMandatory { get; set; }
        public List<ApiEventAttendanceItemDto> Items { get; set; } = new();
    }

    private sealed class ApiEventAttendanceItemDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public string? Note { get; set; }
    }

    public async Task<IActionResult> Index()
    {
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

    [HttpGet]
    public async Task<IActionResult> Event(int eventId, CancellationToken ct)
    {
        if (eventId <= 0) return BadRequest("eventId geçersiz.");

        var dto = await Api.GetFromJsonAsync<ApiEventAttendanceDto>($"{ResourcePath}/event/{eventId}", ct);
        if (dto is null) return NotFound();

        var vm = new EventAttendanceVm
        {
            EventId = dto.EventId,
            ClassId = dto.ClassId,
            EventDateUtc = dto.EventDateUtc,
            EventTitle = string.IsNullOrWhiteSpace(dto.EventTitle) ? "Etkinlik Yoklaması" : dto.EventTitle!,
            IsMandatory = dto.IsMandatory,
            Entries = dto.Items
                .OrderBy(x => x.StudentName)
                .Select(x => new EventAttendanceRowVm
                {
                    StudentId = x.StudentId,
                    StudentName = x.StudentName,
                    Status = x.Status,
                    Note = x.Note
                })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Event(EventAttendanceVm model, CancellationToken ct)
    {
        if (model.EventId <= 0) return BadRequest("eventId gerekli.");

        var entries = model.Entries ?? new List<EventAttendanceRowVm>();

        var payload = new
        {
            items = entries
                .Select(e => new
                {
                    studentId = e.StudentId,
                    status = e.Status,
                    note = string.IsNullOrWhiteSpace(e.Note) ? null : e.Note
                })
                .ToList()
        };

        var res = await Api.PutAsJsonAsync($"{ResourcePath}/event/{model.EventId}", payload, ct);
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
        }
        else
        {
            TempData["Success"] = "Yoklama güncellendi.";
        }

        return RedirectToAction(nameof(Event), new { eventId = model.EventId });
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
