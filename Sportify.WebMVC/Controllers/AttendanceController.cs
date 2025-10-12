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
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class") ?? new();
        return View(classes);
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
            return RedirectToAction("Edit", new { classId = model.ClassId });
        }

        TempData["Success"] = "Yoklama kaydedildi.";
        return RedirectToAction("Edit", new { classId = model.ClassId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int eventId)
    {
        if (eventId <= 0)
        {
            TempData["Error"] = "Geçersiz etkinlik.";
            return RedirectToAction("Index", "Event");
        }

        var att = await Api.GetFromJsonAsync<_EventAttendanceListDto>($"/api/Attendance/event/{eventId}");
        if (att is null)
        {
            TempData["Error"] = "Yoklama listesi alınamadı.";
            return RedirectToAction("Index", "Event");
        }

        _EventDetailDto? ev = null;
        try
        {
            ev = await Api.GetFromJsonAsync<_EventDetailDto>($"/api/Event/{eventId}");
        }
        catch { }

        var vm = new Sportify.WebMVC.Models.Attendance.EventAttendanceEditVm
        {
            EventId = att.EventId,
            EventTitle = ev?.Title,
            StartTime = ev?.StartTime,
            ClassName = ev?.ClassName,
            Items = att.Items?
                .OrderBy(x => x.StudentName)
                .Select(x => new Sportify.WebMVC.Models.Attendance.EventAttendanceRowVm
                {
                    StudentId = x.StudentId,
                    StudentName = x.StudentName ?? string.Empty,
                    Status = x.Status,
                    Note = x.Note,
                    RowVersion = x.RowVersion ?? Array.Empty<byte>()
                })
                .ToList() ?? new()
        };

        if (string.IsNullOrWhiteSpace(vm.ClassName))
        {
            if (att.ClassId.HasValue)
            {
                var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class") ?? new();
                var cls = classes.FirstOrDefault(c => c.Id == att.ClassId.Value);
                vm.ClassName = cls?.Name ?? "-";
            }
            else
            {
                vm.ClassName = "Genel";
            }
        }

        return View(vm);
    }

    // POST: /Attendance/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Sportify.WebMVC.Models.Attendance.EventAttendanceEditVm model)
    {
        if (model is null || model.EventId <= 0)
        {
            TempData["Error"] = "Geçersiz istek.";
            return RedirectToAction("Index", "Event");
        }

        if (model.Items is null || model.Items.Count == 0)
        {
            TempData["Error"] = "Güncellenecek öğrenci bulunamadı.";
            return RedirectToAction(nameof(Edit), new { eventId = model.EventId });
        }

        var payload = new
        {
            Items = model.Items.Select(i => new
            {
                StudentId = i.StudentId,
                Status = i.Status,
                Note = string.IsNullOrWhiteSpace(i.Note) ? null : i.Note,
                RowVersion = i.RowVersion ?? Array.Empty<byte>()
            }).ToList()
        };

        var res = await Api.PutAsJsonAsync($"/api/Attendance/event/{model.EventId}", payload);

        if (res.IsSuccessStatusCode)
        {
            TempData["Success"] = "Yoklama kaydedildi.";
            return RedirectToAction("Index", "Event");
        }

        if ((int)res.StatusCode == 409)
        {
            TempData["Error"] = "Çakışma (409): Kayıt başka biri tarafından güncellendi. Listeyi yenileyip tekrar deneyin.";
            return RedirectToAction(nameof(Edit), new { eventId = model.EventId });
        }

        var reason = res.ReasonPhrase ?? res.StatusCode.ToString();
        TempData["Error"] = $"Yoklama kaydedilemedi: {(int)res.StatusCode} {reason}";
        return RedirectToAction(nameof(Edit), new { eventId = model.EventId });
    }

    private sealed class _EventAttendanceListDto
    {
        public int EventId { get; set; }
        public int? ClassId { get; set; }
        public List<_EventAttendanceItemDto> Items { get; set; } = new();
    }

    private sealed class _EventAttendanceItemDto
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public byte Status { get; set; }
        public string? Note { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    private sealed class _EventDetailDto
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public string? Title { get; set; }
        public DateTime? StartTime { get; set; }
        public string? ClassName { get; set; }
    }

}
