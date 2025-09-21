using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;
using Sportify.Infrastructure.Auth;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class PaymentController(IHttpClientFactory http)
    : BaseController(http)
{
    private const string UsersPath = "/api/User/students";
    private const string ResourcePath = "/api/Payment";

    public async Task<IActionResult> Index(int? studentId, int? year, int? month)
    {
        var students = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>(UsersPath) ?? new();
        ViewBag.Students = students;

        if (studentId is null || studentId <= 0)
            return View(new PaymentListVm { Items = new() });

        var url = $"{ResourcePath}/by-student?studentId={studentId.Value}";
        if (year is not null) url += $"&year={year.Value}";
        if (month is not null) url += $"&month={month.Value}";

        var data = await Api.GetFromJsonAsync<PaymentListVm>(url);
        return View(data ?? new PaymentListVm { StudentId = studentId.Value, Items = new() });
    }

    public async Task<IActionResult> Create(int? studentId)
    {
        var students = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>(UsersPath) ?? new();
        ViewBag.Students = students;

        return View(new PaymentCreateVm
        {
            StudentId = studentId ?? 0,
            DateUtc = DateTime.UtcNow.Date
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentCreateVm model)
    {
        if (model.StudentId <= 0) ModelState.AddModelError(nameof(model.StudentId), "Öğrenci seçiniz.");
        if (model.Amount <= 0) ModelState.AddModelError(nameof(model.Amount), "Tutar pozitif olmalı.");
        if (!ModelState.IsValid) return await Create(model.StudentId);

        var res = await Api.PostAsJsonAsync(ResourcePath, model);
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = $"Ödeme eklenemedi: {(int)res.StatusCode} {res.ReasonPhrase}";
            return await Create(model.StudentId);
        }

        TempData["Success"] = "Ödeme eklendi.";
        var date = model.DateUtc ?? DateTime.UtcNow.Date;
        return RedirectToAction(nameof(Index), new { studentId = model.StudentId, year = date.Year, month = date.Month });
    }
}
