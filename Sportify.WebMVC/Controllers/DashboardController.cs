using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    //[Controller]
    //[Route("[controller]/[action]")]
    public class DashboardController : Controller
    {

        //feyk ulan bu ! üstünde kütahya porselen yazıyo
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalUsers = 134,
                TotalAnnouncements = 6,
                TotalMatches = 14,
                PendingPayments = 9
            };

            return View(model);
        }

    }
}
