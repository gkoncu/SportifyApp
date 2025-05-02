using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;
using Sportify.WebMVC.Models.Helpers;
using System.Net.Http;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class UsersController (IHttpClientFactory _httpClientFactory, IConfiguration _config) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> ChangeClass(int id)
        {
            var client = _httpClientFactory.CreateClient("AuthorizedClient");

            var studentRes = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/user/{id}");
            if (!studentRes.IsSuccessStatusCode) return NotFound();

            var studentJson = await studentRes.Content.ReadAsStringAsync();
            var student = JsonSerializer.Deserialize<UserDetailResponse>(studentJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var classRes = await client.GetAsync($"{_config["ApiBaseUrl"]}/api/class");
            var classJson = await classRes.Content.ReadAsStringAsync();
            var classList = JsonSerializer.Deserialize<List<ClassSelectionItem>>(classJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var model = new ChangeClassViewModel
            {
                StudentId = student.Id,
                StudentName = student.StudentName,
                SelectedClassId = student.ClassId,
                ClassList = classList.Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeClass(ChangeClassViewModel model)
        {
            var client = _httpClientFactory.CreateClient("AuthorizedClient");

            var response = await client.PutAsync(
                $"{_config["ApiBaseUrl"]}/api/user/{model.StudentId}/assign-class/{model.SelectedClassId}",
                null);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Sınıf değiştirilemedi.");
                return View(model);
            }

            return RedirectToAction("Index");
        }
    }
}
