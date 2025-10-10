using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class ClassInfoController(IHttpClientFactory http, ILogger<ClassInfoController> logger)
    : BaseController(http, logger)
{
    private const string ClassesPath = "/api/Class";
    private const string UsersByClassPath = "/api/Users/by-class";
    private const string AccountsPath = "/api/Accounts";
    private const string EventSchedulePath = "/api/Event/class";

    private sealed class ApiClassScheduleItemDto
    {
        public int EventId { get; set; }
        public DateTime StartAtUtc { get; set; }
        public DateTime? EndAtUtc { get; set; }
        public string? Title { get; set; }
        public bool IsMandatory { get; set; }
        public int ExpectedStudentCount { get; set; }
        public int AttendanceTotal { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int ExcusedCount { get; set; }
        public int LateCount { get; set; }
        public int UnknownCount { get; set; }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassesPath}/{id}", ct);
        if (cls is null) return NotFound();

        var students = await Api.GetFromJsonAsync<List<StudentMiniVm>>($"{UsersByClassPath}/{id}", ct)
                       ?? new List<StudentMiniVm>();

        AccountDetailVm? coach = null;
        if (cls.CoachId is Guid cid)
        {
            coach = await Api.GetFromJsonAsync<AccountDetailVm>($"{AccountsPath}/{cid}", ct);
        }

        var scheduleFrom = DateTime.UtcNow.Date.AddDays(-7);
        var scheduleTo = DateTime.UtcNow.Date.AddDays(21);
        var scheduleQuery = $"{EventSchedulePath}/{id}/schedule?from={Uri.EscapeDataString(scheduleFrom.ToString("O"))}&to={Uri.EscapeDataString(scheduleTo.ToString("O"))}";
        var scheduleItems = await Api.GetFromJsonAsync<List<ApiClassScheduleItemDto>>(scheduleQuery, ct) ?? new();

        var vm = new ClassDetailsVm
        {
            Class = cls,
            Students = students,
            Coach = coach,
            Schedule = scheduleItems
                .OrderBy(x => x.StartAtUtc)
                .Select(x => new ClassScheduleItemVm
                {
                    EventId = x.EventId,
                    StartAtUtc = x.StartAtUtc,
                    EndAtUtc = x.EndAtUtc,
                    Title = string.IsNullOrWhiteSpace(x.Title) ? "(Etkinlik)" : x.Title!,
                    IsMandatory = x.IsMandatory,
                    ExpectedStudentCount = x.ExpectedStudentCount,
                    AttendanceTotal = x.AttendanceTotal,
                    PresentCount = x.PresentCount,
                    AbsentCount = x.AbsentCount,
                    ExcusedCount = x.ExcusedCount,
                    LateCount = x.LateCount,
                    UnknownCount = x.UnknownCount
                })
                .ToList()
        };
        return View(vm);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCoach(int id, CancellationToken ct)
    {
        var cls = await Api.GetFromJsonAsync<ClassViewModel>($"{ClassesPath}/{id}", ct);
        if (cls is null) return NotFound();

        var coaches = await Api.GetFromJsonAsync<List<AccountListItemVm>>($"/api/Accounts?role={RoleNames.Coach}", ct)
                      ?? new List<AccountListItemVm>();

        return View(new AssignCoachVm
        {
            ClassId = id,
            CurrentCoachId = cls.CoachId,
            Coaches = coaches
        });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> AssignCoach(AssignCoachVm vm, CancellationToken ct)
    {
        var resp = await Api.PutAsJsonAsync($"{ClassesPath}/{vm.ClassId}/coach", new { coachId = vm.SelectedCoachId }, ct);
        if (!resp.IsSuccessStatusCode) return BadRequest();

        return RedirectToAction(nameof(Details), new { id = vm.ClassId });
    }
}

public sealed class ClassDetailsVm
{
    public ClassViewModel Class { get; set; } = new();
    public List<StudentMiniVm> Students { get; set; } = new();

    public AccountDetailVm? Coach { get; set; }
    public List<ClassScheduleItemVm> Schedule { get; set; } = new();
}

public sealed class StudentMiniVm
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "(Ad belirtilmemiş)";
    public string? Email { get; set; }
}

public sealed class ClassScheduleItemVm
{
    public int EventId { get; set; }
    public DateTime StartAtUtc { get; set; }
    public DateTime? EndAtUtc { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public int ExpectedStudentCount { get; set; }
    public int AttendanceTotal { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int ExcusedCount { get; set; }
    public int LateCount { get; set; }
    public int UnknownCount { get; set; }

    public int RecordedCount => PresentCount + AbsentCount + ExcusedCount + LateCount;
    public int PendingCount => Math.Max(0, ExpectedStudentCount - RecordedCount);
}
