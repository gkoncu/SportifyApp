using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class ClassesController (IHttpClientFactory _httpClientFactory, IConfiguration _config) : Controller
{

    public async Task<IActionResult> Index()
    {

        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var response = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/class");

        if (!response.IsSuccessStatusCode)
            return View(new List<ClassViewModel>());

        var json = await response.Content.ReadAsStringAsync();
        var list = JsonSerializer.Deserialize<List<ClassViewModel>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(ClassViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.CreatedAt = DateTime.UtcNow;

        var client = _httpClientFactory.CreateClient("AuthorizedClient");
        var response = await client.PostAsJsonAsync($"{_config["ApiBaseUrl"]}/api/class", model);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Sınıf oluşturulamadı.");
            return View(model);
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> AssignStudents(int id)
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");

        var classResponse = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/class/{id}");
        if (!classResponse.IsSuccessStatusCode) return NotFound();

        var classJson = await classResponse.Content.ReadAsStringAsync();
        var classData = JsonSerializer.Deserialize<AssignStudentsApiResponse>(classJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var studentsResponse = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/user/students");
        if (!studentsResponse.IsSuccessStatusCode) return NotFound();

        var studentsJson = await studentsResponse.Content.ReadAsStringAsync();
        var students = JsonSerializer.Deserialize<List<UserSelectionItem>>(studentsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var model = new AssignStudentsViewModel
        {
            ClassId = classData.Id,
            ClassName = classData.Name,
            AssignedStudentIds = classData.Students.Select(s => s.Id).ToList(),
            AllStudents = students
        };

        return View(model);
    }


    [HttpPost]
    public async Task<IActionResult> AssignStudents(AssignStudentsViewModel model)
    {
        var client = _httpClientFactory.CreateClient("AuthorizedClient");

        var response = await client.PostAsJsonAsync(
            $"{_config["ApiBaseUrl"]}/api/class/{model.ClassId}/assign-students",
            model.SelectedStudentIds);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Öğrenci atama başarısız.");
            return View(model);
        }

        return RedirectToAction("Index");
    }
}
