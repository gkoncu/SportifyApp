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

    private sealed class _ClassListItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, int? classId, CancellationToken ct)
    {
        if (!from.HasValue && !to.HasValue && !classId.HasValue)
            from = DateTime.Today.AddDays(-1);

        var qs = new List<string>();

        if (from.HasValue)
        {
            var localStart = DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Local);
            var fromUtc = localStart.ToUniversalTime();
            qs.Add($"from={fromUtc:yyyy-MM-ddTHH:mm:ss'Z'}");
        }

        if (to.HasValue)
        {
            var localEndExclusive = DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Local);
            var toUtc = localEndExclusive.ToUniversalTime();
            qs.Add($"to={toUtc:yyyy-MM-ddTHH:mm:ss'Z'}");
        }

        if (classId.HasValue) qs.Add($"classId={classId.Value}");

        var url = ResourcePath + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
        var apiList = await Api.GetFromJsonAsync<List<ApiEventListDto>>(url, ct) ?? new();

        var list = apiList.Select(x =>
        {
            var startLocal = x.StartTime.ToLocalTime();
            var endLocal = x.EndTime?.ToLocalTime();

            return new EventViewModel
            {
                Id = x.Id,
                Title = x.Title ?? "",
                EventDate = startLocal.Date,
                StartTimeOfDay = startLocal.TimeOfDay,
                EndTimeOfDay = endLocal?.TimeOfDay,
                Team = (x.ClassName ?? "Genel"),
                Description = x.Description ?? "",
                IsMandatory = x.IsMandatory
            };
        }).ToList();

        var classes = await Api.GetFromJsonAsync<List<_ClassListItem>>(ClassesApi, ct) ?? new();
        var opts = new List<SelectListItem>
        {
            new SelectListItem("Tümü", "", !classId.HasValue),
            new SelectListItem("Genel", "0", classId.HasValue && classId.Value == 0)
        };
        opts.AddRange(classes.Select(c => new SelectListItem(c.Name, c.Id.ToString(), classId.HasValue && classId.Value == c.Id)));
        ViewBag.ClassFilterOptions = opts;

        return View(list);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var vm = new EventCreateVm
        {
            EventDate = DateTime.Today,
            SelectedClassId = 0
        };

        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();

        var classOptions = new List<SelectListItem>
        {
            new SelectListItem { Value = "0", Text = "Genel", Selected = vm.SelectedClassId == 0 }
        };
        classOptions.AddRange(
            classes.OrderBy(c => c.Name)
                   .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name, Selected = vm.SelectedClassId == c.Id })
        );

        vm.ClassOptions = classOptions;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventCreateVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
            var classOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Genel", Selected = vm.SelectedClassId == 0 }
            };
            classOptions.AddRange(
                classes.OrderBy(c => c.Name)
                       .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name, Selected = vm.SelectedClassId == c.Id })
            );
            vm.ClassOptions = classOptions;
            return View(vm);
        }

        var startLocal = vm.EventDate.Date + vm.StartTimeOfDay;
        var startUtc = DateTime.SpecifyKind(startLocal, DateTimeKind.Local).ToUniversalTime();

        DateTime? endUtc = null;
        if (vm.EndTimeOfDay.HasValue)
        {
            var endLocal = vm.EventDate.Date + vm.EndTimeOfDay.Value;
            endUtc = DateTime.SpecifyKind(endLocal, DateTimeKind.Local).ToUniversalTime();
        }

        var payload = new
        {
            ClassId = vm.SelectedClassId == 0 ? (int?)null : vm.SelectedClassId,
            Type = 0,
            StartTime = startUtc,
            EndTime = endUtc,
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
            var classOptions = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Genel", Selected = vm.SelectedClassId == 0 }
            };
            classOptions.AddRange(
                classes.OrderBy(c => c.Name)
                       .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name, Selected = vm.SelectedClassId == c.Id })
            );
            vm.ClassOptions = classOptions;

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

        var classOptions = new List<SelectListItem>
        {
            new SelectListItem("Genel", "", !dto.ClassId.HasValue)
        };
        classOptions.AddRange(
            classes.Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == dto.ClassId))
        );
        ViewBag.ClassOptions = classOptions;

        var startLocal = dto.StartTime.ToLocalTime();
        var endLocal = dto.EndTime?.ToLocalTime();

        var vm = new EventViewModel
        {
            Id = dto.Id,
            Title = dto.Title ?? "",
            EventDate = startLocal.Date,
            StartTimeOfDay = startLocal.TimeOfDay,
            EndTimeOfDay = endLocal?.TimeOfDay,
            Description = dto.Description,

            ClassId = dto.ClassId,
            IsMandatory = dto.IsMandatory,
            Type = (byte)dto.Type
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EventViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);

        // UI local birleşimi -> UTC
        var startLocal = vm.EventDate.Date + vm.StartTimeOfDay;
        var startUtc = DateTime.SpecifyKind(startLocal, DateTimeKind.Local).ToUniversalTime();

        DateTime? endUtc = null;
        if (vm.EndTimeOfDay.HasValue)
        {
            var endLocal = vm.EventDate.Date + vm.EndTimeOfDay.Value;
            endUtc = DateTime.SpecifyKind(endLocal, DateTimeKind.Local).ToUniversalTime();
        }

        var payload = new
        {
            Id = id,
            ClassId = (int?)vm.ClassId,
            Type = (byte)(vm.Type),
            StartTime = startUtc,
            EndTime = endUtc,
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

    [HttpGet]
    public async Task<IActionResult> BulkGenerate(CancellationToken ct)
    {
        var vm = new EventBulkGenerateVm();

        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class", ct) ?? new();
        vm.ClassOptions = classes
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == vm.SelectedClassId))
            .ToList();

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkGenerate(EventBulkGenerateVm vm, CancellationToken ct)
    {
        if (vm.SelectedClassId <= 0)
            ModelState.AddModelError(nameof(vm.SelectedClassId), "Sınıf seçiniz.");
        if (vm.Weeks < 1 || vm.Weeks > 52)
            ModelState.AddModelError(nameof(vm.Weeks), "Hafta sayısı 1-52 arası olmalı.");
        if (vm.DaysOfWeek is null || vm.DaysOfWeek.Count == 0)
            ModelState.AddModelError(nameof(vm.DaysOfWeek), "En az bir gün seçiniz.");

        if (!ModelState.IsValid)
        {
            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class", ct) ?? new();
            vm.ClassOptions = classes.OrderBy(c => c.Name)
                                     .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == vm.SelectedClassId))
                                     .ToList();
            return View(vm);
        }

        var endDate = vm.StartDate.Date.AddDays(7 * (vm.Weeks - 1) + 6);

        var payload = new
        {
            ClassId = vm.SelectedClassId,
            StartDate = vm.StartDate.ToString("yyyy-MM-dd"),
            EndDate = endDate.ToString("yyyy-MM-dd"),
            DaysOfWeek = vm.DaysOfWeek,
            TimeOfDay = vm.TimeOfDay.ToString(@"hh\:mm\:ss"),
            DurationMinutes = vm.DurationMinutes,
            Type = vm.Type,
            IsMandatory = vm.IsMandatory,
            TitlePattern = vm.TitlePattern,
            SkipDates = (string[]?)null
        };

        var res = await Api.PostAsJsonAsync("/api/Event/generate", payload, ct);
        if (!res.IsSuccessStatusCode)
        {
            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>("/api/Class", ct) ?? new();
            vm.ClassOptions = classes.OrderBy(c => c.Name)
                                     .Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == vm.SelectedClassId))
                                     .ToList();
            ModelState.AddModelError(string.Empty, "Toplu etkinlik oluşturulamadı.");
            return View(vm);
        }

        return RedirectToAction(nameof(Index), new { from = vm.StartDate.ToString("yyyy-MM-dd"), classId = vm.SelectedClassId });
    }

}
