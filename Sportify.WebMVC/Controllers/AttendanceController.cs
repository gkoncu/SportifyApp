using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Attendance;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class AttendanceController(IHttpClientFactory http, ILogger<AttendanceController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Attendance";

    public async Task<IActionResult> Index(int? classId, DateTime? from, DateTime? to)
    {
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class") ?? new();

        if (classes.Count == 0)
        {
            return View(new AttendanceScheduleVm
            {
                Classes = classes,
                SelectedClassId = 0,
                RangeStartUtc = (from ?? DateTime.UtcNow.Date).Date,
                RangeEndUtc = (to ?? (from ?? DateTime.UtcNow.Date).Date.AddDays(14)).Date
            });
        }

        var selectedClassId = classId ?? classes.First().Id;

        var query = new List<string>();
        if (from.HasValue) query.Add($"from={Uri.EscapeDataString(from.Value.ToString("o"))}");
        if (to.HasValue) query.Add($"to={Uri.EscapeDataString(to.Value.ToString("o"))}");

        var requestUrl = $"{ResourcePath}/class/{selectedClassId}/schedule";
        if (query.Count > 0) requestUrl += "?" + string.Join("&", query);

        ClassAttendanceScheduleResponse? schedule = null;
        try
        {
            var response = await Api.GetAsync(requestUrl);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            response.EnsureSuccessStatusCode();
            schedule = await response.Content.ReadFromJsonAsync<ClassAttendanceScheduleResponse>();
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Yoklama programı alınamadı. classId={ClassId}", selectedClassId);
            TempData["Error"] = "Yoklama programı yüklenemedi.";
        }

        schedule ??= new ClassAttendanceScheduleResponse
        {
            ClassId = selectedClassId,
            RangeStartUtc = (from ?? DateTime.UtcNow.Date).Date,
            RangeEndUtc = (to ?? (from ?? DateTime.UtcNow.Date).Date.AddDays(14)).Date
        };

        var vm = new AttendanceScheduleVm
        {
            Classes = classes,
            SelectedClassId = selectedClassId,
            RangeStartUtc = schedule.RangeStartUtc,
            RangeEndUtc = schedule.RangeEndUtc,
            Events = schedule.Events.Select(e => new AttendanceScheduleItemVm
            {
                EventId = e.EventId,
                StartAt = e.StartAt,
                EndAt = e.EndAt,
                IsMandatory = e.IsMandatory,
                Title = e.Title,
                Summary = new AttendanceSummaryVm
                {
                    Total = e.Summary.Total,
                    Present = e.Summary.Present,
                    Absent = e.Summary.Absent,
                    Excused = e.Summary.Excused,
                    Late = e.Summary.Late,
                    Unknown = e.Summary.Unknown
                }
            }).ToList()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Event(int id)
    {
        if (id <= 0) return NotFound();

        EventAttendanceResponse? data = null;
        try
        {
            var response = await Api.GetAsync($"{ResourcePath}/event/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();

            response.EnsureSuccessStatusCode();
            data = await response.Content.ReadFromJsonAsync<EventAttendanceResponse>();
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Etkinlik yoklama detayları alınamadı. eventId={EventId}", id);
            TempData["Error"] = "Etkinlik yoklaması yüklenemedi.";
            return RedirectToAction(nameof(Index));
        }

        if (data is null)
        {
            TempData["Error"] = "Etkinlik yoklaması bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new EventAttendanceVm
        {
            EventId = data.EventId,
            ClassId = data.ClassId,
            Title = data.Title,
            StartAt = data.StartAt,
            EndAt = data.EndAt,
            IsMandatory = data.IsMandatory,
            Items = data.Items
                .OrderBy(x => x.StudentName)
                .Select(i => new EventAttendanceRowVm
                {
                    StudentId = i.StudentId,
                    StudentName = i.StudentName,
                    Status = i.Status,
                    Note = i.Note
                })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateEvent(EventAttendancePostModel model)
    {
        if (model.EventId <= 0) return BadRequest("Geçersiz etkinlik.");

        model.Items ??= new List<EventAttendancePostItem>();

        var payload = new UpdateEventAttendanceRequest
        {
            Items = model.Items
                .Select(i => new UpdateEventAttendanceItem
                {
                    StudentId = i.StudentId,
                    Status = i.Status,
                    Note = string.IsNullOrWhiteSpace(i.Note) ? null : i.Note.Trim()
                })
                .ToList()
        };

        try
        {
            var response = await Api.PutAsJsonAsync($"{ResourcePath}/event/{model.EventId}", payload);
            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Forbid();
            if (response.StatusCode == HttpStatusCode.NotFound)
                return NotFound();
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = $"Yoklama güncellenemedi: {(int)response.StatusCode} {response.ReasonPhrase}";
                return RedirectToAction(nameof(Event), new { id = model.EventId });
            }
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Etkinlik yoklaması güncellenemedi. eventId={EventId}", model.EventId);
            TempData["Error"] = "Yoklama kaydedilemedi.";
            return RedirectToAction(nameof(Event), new { id = model.EventId });
        }

        TempData["Success"] = "Yoklama güncellendi.";
        return RedirectToAction(nameof(Event), new { id = model.EventId });
    }

    private sealed class ClassAttendanceScheduleResponse
    {
        public int ClassId { get; set; }
        public DateTime RangeStartUtc { get; set; }
        public DateTime RangeEndUtc { get; set; }
        public List<ClassAttendanceScheduleItemResponse> Events { get; set; } = new();
    }

    private sealed class ClassAttendanceScheduleItemResponse
    {
        public int EventId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public bool IsMandatory { get; set; }
        public string? Title { get; set; }
        public AttendanceSummaryResponse Summary { get; set; } = new();
    }

    private sealed class AttendanceSummaryResponse
    {
        public int Total { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Excused { get; set; }
        public int Late { get; set; }
        public int Unknown { get; set; }
    }

    private sealed class EventAttendanceResponse
    {
        public int EventId { get; set; }
        public int? ClassId { get; set; }
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public string? Title { get; set; }
        public bool IsMandatory { get; set; }
        public List<EventAttendanceItemResponse> Items { get; set; } = new();
    }

    private sealed class EventAttendanceItemResponse
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public AttendanceStatus Status { get; set; }
        public string? Note { get; set; }
    }

    private sealed class UpdateEventAttendanceRequest
    {
        public List<UpdateEventAttendanceItem> Items { get; set; } = new();
    }

    private sealed class UpdateEventAttendanceItem
    {
        public int StudentId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Note { get; set; }
    }
}
