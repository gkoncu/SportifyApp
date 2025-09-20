using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.Infrastructure.Auth;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class ClassInfoController(IHttpClientFactory http, ILogger<ClassInfoController> logger)
    : BaseController(http, logger)
{
    private const string ClassesPath = "/api/Class";

    public async Task<IActionResult> Details(int id)
    {
        var cls = await SafeGet<ClassViewModel>($"{ClassesPath}/{id}");
        if (cls is null) return NotFound();

        var students = await LoadStudentsForClassAsync(id);

        var vm = new ClassDetailsVm
        {
            Class = cls,
            Students = students
        };
        return View(vm);
    }

    // ------------ helpers ------------
    private async Task<T?> SafeGet<T>(string path)
    {
        try { return await Api.GetFromJsonAsync<T>(path); }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "GET {Path} sırasında hata.", path);
            return default;
        }
    }

    private async Task<List<StudentMiniVm>> LoadStudentsForClassAsync(int classId)
    {
        var result = new List<StudentMiniVm>();

        try
        {
            using var resp = await Api.GetAsync($"/api/Users/by-class/{classId}");
            if (resp.IsSuccessStatusCode)
            {
                await using var st = await resp.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(st);
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in doc.RootElement.EnumerateArray())
                    {
                        var (id, name, email) = ReadStudentFields(item);
                        result.Add(new StudentMiniVm { Id = id, DisplayName = name, Email = email });
                    }
                    return result;
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "by-class endpoint okurken hata. classId={Id}", classId);
        }

        try
        {
            using var resp2 = await Api.GetAsync($"{ClassesPath}/{classId}");
            if (!resp2.IsSuccessStatusCode) return result;

            await using var st2 = await resp2.Content.ReadAsStreamAsync();
            using var doc2 = await JsonDocument.ParseAsync(st2);

            var root = doc2.RootElement;
            if (root.TryGetProperty("students", out var arr) && arr.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in arr.EnumerateArray())
                {
                    var (id, name, email) = ReadStudentFields(item);
                    result.Add(new StudentMiniVm { Id = id, DisplayName = name, Email = email });
                }
            }
            else if (root.TryGetProperty("Students", out var arr2) && arr2.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in arr2.EnumerateArray())
                {
                    var (id, name, email) = ReadStudentFields(item);
                    result.Add(new StudentMiniVm { Id = id, DisplayName = name, Email = email });
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Sınıf detayından öğrenciler okunamadı. classId={Id}", classId);
        }

        return result;
    }

    private static (int id, string name, string? email) ReadStudentFields(JsonElement item)
    {
        var id = TryGetInt(item, "id")
                 ?? TryGetInt(item, "Id")
                 ?? 0;

        var name = TryGetString(item, "studentName")
                   ?? TryGetString(item, "StudentName")
                   ?? TryGetString(item, "displayName")
                   ?? TryGetString(item, "DisplayName")
                   ?? TryGetString(item, "username")
                   ?? TryGetString(item, "Username")
                   ?? "(Ad belirtilmemiş)";

        var email = TryGetString(item, "email") ?? TryGetString(item, "Email");
        return (id, name, email);
    }

    private static int? TryGetInt(JsonElement elem, string prop)
        => elem.TryGetProperty(prop, out var p) && p.TryGetInt32(out var v) ? v : null;

    private static string? TryGetString(JsonElement elem, string prop)
        => elem.TryGetProperty(prop, out var p) ? p.GetString() : null;
}

public sealed class ClassDetailsVm
{
    public ClassViewModel Class { get; set; } = new();
    public List<StudentMiniVm> Students { get; set; } = new();
}

public sealed class StudentMiniVm
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "(Ad belirtilmemiş)";
    public string? Email { get; set; }
}
