using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using System.Net;
using System.Numerics;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Models.Helpers;
using System.Text.Json;

namespace Sportify.WebMVC.Controllers
{
    [Authorize]
    public sealed class PeopleController(IHttpClientFactory http, ILogger<PeopleController> logger)
        : BaseController(http, logger)
    {
        private const string AccountsPath = "/api/Accounts";
        private const string ClassesPath = "/api/Class";
        private const string AuthPath = "/api/Auth/register";
        private const string ClassApi = "/api/Class";
        private const string UserApi = "/api/User";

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

            var resp = await Api.PostAsJsonAsync(AuthPath, body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(txt) ? "Koç oluşturulamadı." : txt);
                return View(vm);
            }

            var ok = await resp.Content.ReadFromJsonAsync<RegisterResultVm>(cancellationToken: ct);

            if (ok is not null)
            {
                var profile = new
                {
                    firstName = vm.FirstName,
                    lastName = vm.LastName,
                    phoneNumber = vm.PhoneNumber
                };
                var upd = await Api.PutAsJsonAsync($"{AccountsPath}/{ok.Id}/profile", profile, ct);
                if (!upd.IsSuccessStatusCode)
                {
                    TempData["Warning"] = "Profil adı güncellenemedi; daha sonra düzenleyebilirsiniz.";
                }
            }

            return ok is null ? RedirectToAction(nameof(Coaches))
                              : RedirectToAction(nameof(Coach), new { id = ok.Id });
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> DeleteCoachConfirm(Guid id, CancellationToken ct)
        {
            var coach = await Api.GetFromJsonAsync<AccountDetailVm>($"{AccountsPath}/{id}", ct);
            if (coach is null) return NotFound();

            var classes = await Api.GetFromJsonAsync<List<DashboardClassListItemVm>>($"{ClassesPath}/by-coach/{id}", ct)
                          ?? new List<DashboardClassListItemVm>();

            var vm = new CoachDeleteConfirmVm { Coach = coach, AssignedClasses = classes };
            return View(vm);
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

            var resp = await Api.PostAsJsonAsync(AuthPath, body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var txt = await resp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(txt) ? "Admin oluşturulamadı." : txt);
                return View(vm);
            }

            var ok = await resp.Content.ReadFromJsonAsync<RegisterResultVm>(cancellationToken: ct);
            if (ok is not null)
            {
                var profile = new
                {
                    firstName = vm.FirstName,
                    lastName = vm.LastName,
                    phoneNumber = vm.PhoneNumber
                };
                var upd = await Api.PutAsJsonAsync($"{AccountsPath}/{ok.Id}/profile", profile, ct);
                if (!upd.IsSuccessStatusCode)
                {
                    TempData["Warning"] = "Profil adı güncellenemedi; daha sonra düzenleyebilirsiniz.";
                }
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

        // --------------------- STUDENTS ---------------------

        [HttpGet("/People/StudentAttendance/{id:int}")]
        [Authorize(Policy = Policies.AdminOrCoach)]
        public async Task<IActionResult> StudentAttendance(int id, DateTime? from, DateTime? to, CancellationToken ct)
        {
            if (!from.HasValue && !to.HasValue)
                from = DateTime.Today.AddDays(-90);

            var qs = new List<string>();
            if (from.HasValue) qs.Add($"from={from.Value:yyyy-MM-dd}");
            if (to.HasValue) qs.Add($"to={to.Value:yyyy-MM-dd}");

            var url = $"/api/Attendance/student/{id}" + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
            var rows = await Api.GetFromJsonAsync<List<StudentAttendanceVm>>(url, ct) ?? new();

            ViewBag.StudentId = id;
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            return View("StudentAttendance", rows);
        }

        [HttpGet]
        public async Task<IActionResult> CreateStudent(int? classId, CancellationToken ct)
        {
            var vm = new CreateStudentVm
            {
                SelectedClassId = classId
            };

            if (!classId.HasValue && User.IsInRole(RoleNames.Admin))
            {
                var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                vm.ClassOptions = classes
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(CreateStudentVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                if (User.IsInRole(RoleNames.Admin))
                {
                    var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                    vm.ClassOptions = classes
                        .OrderBy(c => c.Name)
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                        .ToList();
                }
                return View(vm);
            }

            int? classId = vm.SelectedClassId;

            var registerBody = new
            {
                email = vm.Email,
                phoneNumber = vm.PhoneNumber,
                password = vm.Password,
                role = "student"
            };

            using var registerResp = await Api.PostAsJsonAsync(AuthPath, registerBody, ct);
            if (!registerResp.IsSuccessStatusCode)
            {
                var err = await registerResp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError("", $"Kullanıcı oluşturulamadı: {err}");
                if (User.IsInRole(RoleNames.Admin))
                {
                    var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                    vm.ClassOptions = classes
                        .OrderBy(c => c.Name)
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                        .ToList();
                }
                return View(vm);
            }

            var fullName = $"{vm.FirstName} {vm.LastName}".Trim();

            var domainStudentPayload = new
            {
                ClassId = classId,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                StudentAge = vm.StudentAge,
                Team = vm.Team,
                Address = vm.Address,
                Email = vm.Email,
                Phone = vm.PhoneNumber,
                FatherName = vm.FatherName,
                FatherPhone = vm.FatherPhone,
                FatherEmail = vm.FatherEmail,
                MotherName = vm.MotherName,
                MotherPhone = vm.MotherPhone,
                MotherEmail = vm.MotherEmail,
            };

            using var createResp = await Api.PostAsJsonAsync($"{UserApi}/create-student", domainStudentPayload, ct);
            if (!createResp.IsSuccessStatusCode)
            {
                var err = await createResp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError("", $"Öğrenci profili oluşturulamadı: {err}");
                if (User.IsInRole(RoleNames.Admin))
                {
                    var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                    vm.ClassOptions = classes
                        .OrderBy(c => c.Name)
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                        .ToList();
                }
                return View(vm);
            }

            var created = await createResp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            if (!created.TryGetProperty("id", out var idProp) || idProp.ValueKind != JsonValueKind.Number)
            {
                ModelState.AddModelError("", "Öğrenci profili oluşturuldu ancak Id okunamadı.");
                if (User.IsInRole(RoleNames.Admin))
                {
                    var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                    vm.ClassOptions = classes
                        .OrderBy(c => c.Name)
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                        .ToList();
                }
                return View(vm);
            }

            var newStudentId = idProp.GetInt32();

            if (classId.HasValue)
            {
                using var assignResp = await Api.PutAsync($"{UserApi}/{newStudentId}/assign-class/{classId.Value}", null, ct);
                if (!assignResp.IsSuccessStatusCode)
                {
                    var err = await assignResp.Content.ReadAsStringAsync(ct);
                    ModelState.AddModelError("", $"Sınıf ataması başarısız: {err}");
                    if (User.IsInRole(RoleNames.Admin))
                    {
                        var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassApi, ct) ?? new();
                        vm.ClassOptions = classes
                            .OrderBy(c => c.Name)
                            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                            .ToList();
                    }
                    return View(vm);
                }

                return RedirectToAction("Details", "ClassInfo", new { id = classId.Value });
            }

            return RedirectToAction("Students", "People");
        }

        [HttpGet]
        public async Task<IActionResult> StudentEdit(int id, CancellationToken ct)
        {
            var dto = await Api.GetFromJsonAsync<StudentDetailVm>($"{UserApi}/{id}", ct);
            if (dto is null) return NotFound();

            var vm = new StudentEditVm
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                StudentAge = dto.StudentAge,
                Team = dto.Team,
                Address = dto.Address,
                FatherName = dto.FatherName,
                FatherPhone = dto.FatherPhone,
                FatherEmail = dto.FatherEmail,
                MotherName = dto.MotherName,
                MotherPhone = dto.MotherPhone,
                MotherEmail = dto.MotherEmail,
                ClassId = dto.ClassId
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StudentEdit(StudentEditVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(vm);

            var body = new
            {
                firstName = vm.FirstName,
                lastName = vm.LastName,
                studentAge = vm.StudentAge,
                team = vm.Team,     
                address = vm.Address,
                fatherName = vm.FatherName,
                fatherPhone = vm.FatherPhone,
                fatherEmail = vm.FatherEmail,
                motherName = vm.MotherName,
                motherPhone = vm.MotherPhone,
                motherEmail = vm.MotherEmail
            };

            var resp = await Api.PutAsJsonAsync($"{AccountsPath}/profile/{vm.Id}", body, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync(ct);
                ModelState.AddModelError(string.Empty, $"Güncelleme başarısız: {err}");
                return View(vm);
            }

            return RedirectToAction(nameof(StudentDetails), new { id = vm.Id });
        }

        private static string SplitFirst(string? full)
        {
            if (string.IsNullOrWhiteSpace(full)) return "";
            var parts = full.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0];
            return string.Join(" ", parts[..^1]);
        }
        private static string SplitLast(string? full)
        {
            if (string.IsNullOrWhiteSpace(full)) return "";
            var parts = full.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts[^1];
        }

        [Authorize(Policy = Policies.AdminOrCoach)]
        public async Task<IActionResult> Students(CancellationToken ct)
        {

            var list = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>($"{UserApi}/students", ct)
                       ?? new List<StudentListItemViewModel>();

            var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath, ct) ?? new();
            var classMap = classes.ToDictionary(c => c.Id, c => c.Name);

            var result = new List<StudentListWithClassVm>(list.Count);
            foreach (var s in list)
            {
                int? classId = null;
                try
                {
                    using var resp = await Api.GetAsync($"{UserApi}/{s.Id}", ct);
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
                    : "-";

                result.Add(new StudentListWithClassVm
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    ClassName = className
                });
            }

            return View(result);
        }

        [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Coach}")]
        public async Task<IActionResult> StudentDetails(int id, CancellationToken ct)
        {
            var user = await Api.GetFromJsonAsync<UserDetailDto>($"{UserApi}/{id}", ct);
            if (user is null) return NotFound();

            string? className = null;
            if (user.ClassId.HasValue)
            {
                var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath, ct) ?? new();
                className = classes.FirstOrDefault(c => c.Id == user.ClassId.Value)?.Name;
            }
            ViewBag.ClassName = className;


            var vm = new StudentDetailVm
            {
                Id = user.Id,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Phone = user.Phone,
                Address = user.Address ?? string.Empty,
                Team = user.Team,
                StudentAge = user.StudentAge,
                FatherName = user.FatherName,
                FatherPhone = user.FatherPhone,
                FatherEmail = user.FatherEmail,
                MotherName = user.MotherName,
                MotherPhone = user.MotherPhone,
                MotherEmail = user.MotherEmail,
                ClassId = user.ClassId
            };

            return View(vm);
        }

        [HttpGet]
        [Authorize(Roles = $"{RoleNames.Admin}")]
        public async Task<IActionResult> StudentDelete(int id, CancellationToken ct)
        {
            var dto = await Api.GetFromJsonAsync<UserDetailDto>($"{UserApi}/{id}", ct);
            if (dto is null) return NotFound();

            string? className = null;
            if (dto.ClassId.HasValue)
            {
                var classes = await Api.GetFromJsonAsync<List<ClassViewModel>>(ClassesPath, ct) ?? new();
                className = classes.FirstOrDefault(c => c.Id == dto.ClassId.Value)?.Name;
            }
            ViewBag.ClassName = className;

            var vm = new StudentDetailVm
            {
                Id = dto.Id,
                FirstName = dto.FirstName ?? string.Empty,
                LastName = dto.LastName ?? string.Empty,
                ClassId = dto.ClassId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RoleNames.Admin}")]
        public async Task<IActionResult> StudentDeleteConfirmed(int id, CancellationToken ct)
        {
            using var resp = await Api.DeleteAsync($"{UserApi}/{id}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = "Öğrenci silinemedi.";
                return RedirectToAction(nameof(StudentDetails), new { id });
            }

            TempData["Info"] = "Öğrenci silindi.";
            return RedirectToAction(nameof(Students));
        }
    }

}

