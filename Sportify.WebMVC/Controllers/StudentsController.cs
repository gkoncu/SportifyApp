using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Helpers;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class StudentsController(IHttpClientFactory http, ILogger<StudentsController> logger)
    : BaseController(http, logger)
{
    private const string UsersApi = "/api/User";
    private const string ClassesApi = "/api/Class";

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>($"{UsersApi}/students", ct)
                   ?? new List<StudentListItemViewModel>();

        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesApi, ct) ?? new();
        var classMap = classes.ToDictionary(c => c.Id, c => c.Name);

        var result = new List<StudentListWithClassVm>(list.Count);
        foreach (var s in list)
        {
            int? classId = null;
            try
            {
                using var resp = await Api.GetAsync($"{UsersApi}/{s.Id}", ct);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync(ct);
                    var user = JsonSerializer.Deserialize<UserDetailResponse>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    classId = user?.ClassId;
                }
            }
            catch {}

            var className = classId.HasValue && classMap.TryGetValue(classId.Value, out var name)
                ? name
                : "Atanmış Sınıf Yok";

            result.Add(new StudentListWithClassVm
            {
                Id = s.Id,
                FullName = s.FullName,
                ClassName = className
            });
        }

        return View(result);
    }
}