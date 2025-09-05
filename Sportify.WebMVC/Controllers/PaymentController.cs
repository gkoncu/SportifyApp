using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class PaymentController : BaseController
{
    public PaymentController(IHttpClientFactory http) : base(http) { }

    public async Task<IActionResult> Index(int? studentId, int? year, int? month)
    {
        var students = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>("api/User/students") ?? new();
        ViewBag.Students = students;

        if (studentId is null || studentId <= 0)
        {
            return View(new PaymentListVm
            {
                StudentId = 0,
                Year = DateTime.UtcNow.Year,
                Month = DateTime.UtcNow.Month
            });
        }

        var y = year ?? DateTime.UtcNow.Year;
        var m = month ?? DateTime.UtcNow.Month;

        var resp = await Api.GetFromJsonAsync<PaymentListVm>($"api/Payment/by-student/{studentId}?year={y}&month={m}");

        var model = resp ?? new PaymentListVm { Items = new List<PaymentListItemVm>(), Total = 0, Year = y, Month = m };
        model.StudentId = studentId.Value; 
        model.Year = y;                  
        model.Month = m;                 

        return View(model);
    }

    public async Task<IActionResult> Create(int? studentId)
    {
        var students = await Api.GetFromJsonAsync<List<StudentListItemViewModel>>("api/User/students") ?? new();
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

        var res = await Api.PostAsJsonAsync("api/Payment", model);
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
