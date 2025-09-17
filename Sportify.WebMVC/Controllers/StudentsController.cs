using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Roles = "admin")]
public sealed class StudentsController : BaseController
{
    private const string ResourcePath = "/api/User/students";

    public StudentsController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    public Task<IActionResult> Index() =>
        GetList<StudentListItemViewModel>(ResourcePath);
}
