using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize]
    public sealed class PeopleController(IHttpClientFactory http, ILogger<PeopleController> logger)
        : BaseController(http, logger)
    {
        private const string AccountsPath = "/api/Accounts";
        private const string ClassesPath = "/api/Class";
        private const string AuthPath = "/api/Auth";

        // --------------------- COACHES ---------------------

        [HttpGet]
        public async Task<IActionResult> Coaches(CancellationToken ct)
        {
            var coaches = await Api.GetFromJsonAsync<List<AccountListItemVm>>($"{AccountsPath}?role={RoleNames.Coach}", ct)
                          ?? new List<AccountListItemVm>();
            return View(coaches);
        }

        [HttpGet]
        public async Task<IActionResult> Coach(Guid id, CancellationToken ct)
        {
            var account = await Api.GetFromJsonAsync<AccountDetailVm>($"{AccountsPath}/{id}", ct);
            if (account is null) return NotFound();

            var classes = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>($"{ClassesPath}/by-coach/{id}", ct)
                          ?? new List<DashboardClassListItemVm>();

            var unassigned = User.IsInRole(RoleNames.Admin)
                ? (await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>($"{ClassesPath}/unassigned", ct)
                    ?? new List<DashboardClassListItemVm>())
                : new List<DashboardClassListItemVm>();

            return View(new CoachDetailPageVm
            {
                Coach = account,
                Classes = classes,
                Unassigned = unassigned
            });
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult CreateCoach() => View(new CreateCoachVm());

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> CreateCoach(CreateCoachVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(vm);

            var body = new
            {
                email = vm.Email,
                phoneNumber = vm.PhoneNumber,
                password = vm.Password,
                role = RoleNames.Coach
            };

            var resp = await Api.PostAsJsonAsync($"{AuthPath}/register", body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(txt) ? "Koç oluşturulamadı." : txt);
                return View(vm);
            }

            var ok = await resp.Content.ReadFromJsonAsync<RegisterResultVm>(cancellationToken: ct);
            return ok is null ? RedirectToAction(nameof(Coaches))
                              : RedirectToAction(nameof(Coach), new { id = ok.Id });
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> DeleteCoach(Guid id, CancellationToken ct)
        {
            var resp = await Api.DeleteAsync($"{AccountsPath}/{id}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = await resp.Content.ReadAsStringAsync(ct);
            }
            return RedirectToAction(nameof(Coaches));
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> AssignClassToCoach(Guid id, int classId, CancellationToken ct)
        {
            var resp = await Api.PutAsJsonAsync($"/api/Class/{classId}/coach", new { coachId = id }, ct);
            if (!resp.IsSuccessStatusCode) return BadRequest();
            return RedirectToAction(nameof(Coach), new { id });
        }

        // --------------------- ADMINS ---------------------

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Admins(CancellationToken ct)
        {
            var admins = await Api.GetFromJsonAsync<List<AccountListItemVm>>($"{AccountsPath}?role={RoleNames.Admin}", ct)
                        ?? new List<AccountListItemVm>();
            return View(admins);
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult CreateAdmin() => View(new CreateCoachVm());

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> CreateAdmin(CreateCoachVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(vm);

            var body = new
            {
                email = vm.Email,
                phoneNumber = vm.PhoneNumber,
                password = vm.Password,
                role = RoleNames.Admin
            };

            var resp = await Api.PostAsJsonAsync($"{AuthPath}/register", body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(txt) ? "Admin oluşturulamadı." : txt);
                return View(vm);
            }

            return RedirectToAction(nameof(Admins));
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> DeleteAdmin(Guid id, CancellationToken ct)
        {
            var resp = await Api.DeleteAsync($"{AccountsPath}/{id}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = await resp.Content.ReadAsStringAsync(ct);
            }
            return RedirectToAction(nameof(Admins));
        }
    }
}
