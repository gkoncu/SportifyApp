using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Infrastructure.Auth;
using Sportify.WebMVC.Infrastructure;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers;

[Authorize(Policy = Policies.AdminOrCoach)]
public sealed class StudentsController(IHttpClientFactory http, ILogger<StudentsController> logger)
    : BaseController(http, logger)
{
    private const string ResourcePath = "/api/User/students";

    public Task<IActionResult> Index() =>
        GetList<StudentListItemViewModel>(ResourcePath);
}
