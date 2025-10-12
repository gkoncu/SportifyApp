using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models.Event;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.WebMVC.Models;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class EventController(IHttpClientFactory http, ILogger<EventController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/Event";
    private const string ClassesApi = "/api/Class";

    private sealed class ApiEventListDto
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public int Type { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsMandatory { get; set; }
        public string? Title { get; set; }
        public string? ClassName { get; set; }
        public string? Description { get; set; }
    }

    private sealed class ApiEventDetailDto
    {
        public int Id { get; set; }
        public int? ClassId { get; set; }
        public int Type { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsMandatory { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, CancellationToken ct)
    {
        if (!from.HasValue && !to.HasValue)
            from = DateTime.Today.AddDays(-1);

        var qs = new List<string>();
        if (from.HasValue) qs.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) qs.Add($"to={to.Value:yyyy-MM-dd}");

        var url = ResourcePath + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");

        var apiList = await Api.GetFromJsonAsync<List<ApiEventListDto>>(url, ct) ?? new();

        var list = apiList.Select(x => new EventViewModel
        {
            Id = x.Id,
            Title = x.Title ?? "",
            EventDate = x.StartTime,
            StartTimeOfDay = x.EndTime.HasValue
                ? x.StartTime.TimeOfDay
                : x.StartTime.TimeOfDay,
            EndTimeOfDay = x.EndTime?.TimeOfDay,

            Team = x.ClassName ?? "",
            Description = x.Description ?? ""
        }).ToList();

        return View(list);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var vm = new EventCreateVm { EventDate = DateTime.Today };
        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
        vm.ClassOptions = classes
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventCreateVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
            vm.ClassOptions = classes
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
            return View(vm);
        }

        var start = vm.EventDate.Date + vm.StartTimeOfDay;
        DateTime? end = vm.EndTimeOfDay.HasValue ? vm.EventDate.Date + vm.EndTimeOfDay.Value : null;

        var payload = new
        {
            ClassId = vm.SelectedClassId,
            Type = 0,
            StartTime = start,
            EndTime = end,
            IsMandatory = vm.IsMandatory,
            Title = vm.Title,
            Description = vm.Description,
            Notes = (string?)null,
            MatchDetail = (object?)null
        };

        var res = await Api.PostAsJsonAsync(ResourcePath, payload, ct);
        if (!res.IsSuccessStatusCode)
        {
            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
            vm.ClassOptions = classes
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            ModelState.AddModelError("", "Etkinlik oluşturulamadı. Lütfen alanları kontrol edin.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var dto = await Api.GetFromJsonAsync<ApiEventDetailDto>($"{ResourcePath}/{id}", ct);
        if (dto is null) return NotFound();

        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
        ViewBag.ClassOptions = classes
            .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == dto.ClassId))
            .ToList();

        var vm = new EventViewModel
        {
            Id = dto.Id,
            Title = dto.Title ?? "",
            EventDate = dto.StartTime.Date,
            StartTimeOfDay = dto.StartTime.TimeOfDay,
            EndTimeOfDay = dto.EndTime?.TimeOfDay,
            Description = dto.Description
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);

        var start = vm.EventDate.Date + vm.StartTimeOfDay;
        DateTime? end = vm.EndTimeOfDay.HasValue ? vm.EventDate.Date + vm.EndTimeOfDay.Value : null;

        var payload = new
        {
            Id = id,
            ClassId = (int?)vm.ClassId,
            Type = (byte)(vm.Type),
            StartTime = start,
            EndTime = end,
            IsMandatory = vm.IsMandatory,
            Title = vm.Title,
            Description = vm.Description,
            Notes = vm.Notes
        };

        var res = await Api.PutAsJsonAsync($"{ResourcePath}/{id}", payload, ct);
        if (res.IsSuccessStatusCode)
        {
            TempData["Success"] = "Etkinlik güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        var body = await res.Content.ReadAsStringAsync(ct);
        ModelState.AddModelError(string.Empty, $"Etkinlik güncellenemedi: {(int)res.StatusCode} {res.ReasonPhrase}. {body}");
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            TempData["Error"] = "Geçersiz etkinlik.";
            return RedirectToAction(nameof(Index));
        }

        var res = await Api.DeleteAsync($"/api/Event/{id}", ct);
        if (res.IsSuccessStatusCode)
        {
            TempData["Success"] = "Etkinlik silindi.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = $"Silinemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
        return RedirectToAction(nameof(Index));
    }
}
