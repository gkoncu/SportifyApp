using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Event;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class EventController(IHttpClientFactory http, ILogger<EventController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Event";
    private const string ClassResourcePath = "/api/Class";

    private sealed class ApiEventListDto
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public EventType Type { get; set; }
        public bool IsMandatory { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }

    private sealed class ApiEventDetailDto
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public EventType Type { get; set; }
        public bool IsMandatory { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
    }

    public async Task<IActionResult> Index(int? classId, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var classes = await LoadClassesAsync(ct);

        var rangeStart = (from ?? DateTime.Today).Date;
        var rangeEnd = (to ?? rangeStart.AddDays(14)).Date;
        if (rangeEnd < rangeStart)
        {
            TempData["Error"] = "Bitiş tarihi başlangıç tarihinden küçük olamaz.";
            rangeEnd = rangeStart;
        }

        var query = new List<string>
        {
            $"from={Uri.EscapeDataString(rangeStart.ToString("o"))}",
            $"to={Uri.EscapeDataString(rangeEnd.AddDays(1).AddTicks(-1).ToString("o"))}"
        };

        if (classId.HasValue)
        {
            query.Add($"classId={classId.Value}");
        }

        var requestUrl = ResourcePath;
        if (query.Count > 0)
        {
            requestUrl += "?" + string.Join("&", query);
        }

        List<ApiEventListDto>? apiList = null;
        try
        {
            apiList = await Api.GetFromJsonAsync<List<ApiEventListDto>>(requestUrl, ct);
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Etkinlik listesi alınırken hata oluştu.");
            TempData["Error"] = "Etkinlikler yüklenemedi.";
        }

        var vm = new EventListPageVm
        {
            Classes = classes,
            SelectedClassId = classId,
            RangeStartUtc = rangeStart,
            RangeEndUtc = rangeEnd
        };

        if (apiList is not null)
        {
            vm.Events = apiList
                .OrderBy(e => e.StartTime)
                .Select(e => new EventListItemVm
                {
                    Id = e.Id,
                    ClassId = e.ClassId,
                    ClassName = e.ClassName ?? classes.FirstOrDefault(c => c.Id == e.ClassId)?.Name ?? "-",
                    Type = e.Type,
                    IsMandatory = e.IsMandatory,
                    StartAt = e.StartTime,
                    EndAt = e.EndTime,
                    Title = e.Title,
                    Description = e.Description
                })
                .ToList();
        }

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? classId, CancellationToken ct)
    {
        var vm = new EventFormVm();
        if (classId.HasValue)
        {
            vm.ClassId = classId.Value;
        }

        vm = await BuildFormVmAsync(vm, ct);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventFormVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            vm = await BuildFormVmAsync(vm, ct);
            return View(vm);
        }

        var (start, end) = BuildDateTimes(vm.EventDate, vm.StartTimeOfDay, vm.EndTimeOfDay);

        var payload = new
        {
            ClassId = vm.ClassId,
            Type = vm.Type,
            StartTime = start,
            EndTime = end,
            IsMandatory = vm.IsMandatory,
            Title = vm.Title,
            Description = vm.Description,
            Notes = vm.Notes,
            MatchDetail = (object?)null
        };

        try
        {
            var response = await Api.PostAsJsonAsync(ResourcePath, payload, ct);
            if (!response.IsSuccessStatusCode)
            {
                Logger.LogWarning("Event create failed with status {Status}", response.StatusCode);
                TempData["Error"] = "Etkinlik oluşturulamadı.";
                vm = await BuildFormVmAsync(vm, ct);
                return View(vm);
            }
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Event create request failed");
            TempData["Error"] = "Etkinlik oluşturulamadı.";
            vm = await BuildFormVmAsync(vm, ct);
            return View(vm);
        }

        TempData["Success"] = "Etkinlik oluşturuldu.";
        return RedirectToAction(nameof(Index), new { classId = vm.ClassId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var dto = await Api.GetFromJsonAsync<ApiEventDetailDto>($"{ResourcePath}/{id}", ct);
        if (dto is null)
        {
            return NotFound();
        }

        var vm = new EventFormVm
        {
            Id = dto.Id,
            Title = dto.Title ?? string.Empty,
            ClassId = dto.ClassId,
            Type = dto.Type,
            IsMandatory = dto.IsMandatory,
            EventDate = dto.StartTime.Date,
            StartTimeOfDay = dto.StartTime.TimeOfDay,
            EndTimeOfDay = dto.EndTime?.TimeOfDay,
            Description = dto.Description,
            Notes = dto.Notes
        };

        vm = await BuildFormVmAsync(vm, ct);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventFormVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            vm = await BuildFormVmAsync(vm, ct);
            return View(vm);
        }

        var (start, end) = BuildDateTimes(vm.EventDate, vm.StartTimeOfDay, vm.EndTimeOfDay);

        var payload = new
        {
            Id = id,
            ClassId = vm.ClassId,
            Type = vm.Type,
            StartTime = start,
            EndTime = end,
            IsMandatory = vm.IsMandatory,
            Title = vm.Title,
            Description = vm.Description,
            Notes = vm.Notes,
            MatchDetail = (object?)null
        };

        try
        {
            var response = await Api.PutAsJsonAsync($"{ResourcePath}/{id}", payload, ct);
            if (!response.IsSuccessStatusCode)
            {
                Logger.LogWarning("Event update failed with status {Status}", response.StatusCode);
                TempData["Error"] = "Etkinlik güncellenemedi.";
                vm = await BuildFormVmAsync(vm, ct);
                return View(vm);
            }
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Event update request failed");
            TempData["Error"] = "Etkinlik güncellenemedi.";
            vm = await BuildFormVmAsync(vm, ct);
            return View(vm);
        }

        TempData["Success"] = "Etkinlik güncellendi.";
        return RedirectToAction(nameof(Index), new { classId = vm.ClassId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? classId, CancellationToken ct)
    {
        try
        {
            var response = await Api.DeleteAsync($"{ResourcePath}/{id}", ct);
            if (!response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NotFound)
            {
                Logger.LogWarning("Event delete failed with status {Status}", response.StatusCode);
                TempData["Error"] = "Etkinlik silinemedi.";
            }
            else
            {
                TempData["Success"] = "Etkinlik silindi.";
            }
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Event delete request failed");
            TempData["Error"] = "Etkinlik silinemedi.";
        }

        return RedirectToAction(nameof(Index), new { classId });
    }

    private async Task<EventFormVm> BuildFormVmAsync(EventFormVm vm, CancellationToken ct)
    {
        var classes = await LoadClassesAsync(ct);
        vm.ClassOptions = classes
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = vm.ClassId.HasValue && vm.ClassId.Value == c.Id
            })
            .ToList();

        return vm;
    }

    private async Task<List<ClassViewModel>> LoadClassesAsync(CancellationToken ct)
    {
        try
        {
            return await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassResourcePath, ct) ?? new List<ClassViewModel>();
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "Sınıf listesi alınamadı");
            TempData["Error"] = "Sınıf listesi yüklenemedi.";
            return new List<ClassViewModel>();
        }
    }

    private static (DateTime Start, DateTime? End) BuildDateTimes(DateTime date, TimeSpan start, TimeSpan? end)
    {
        var startDateTime = date.Date + start;
        DateTime? endDateTime = end.HasValue ? date.Date + end.Value : null;
        return (startDateTime, endDateTime);
    }
}
