using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = RoleNames.Admin)]
    public class AdminController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            return Ok(new
            {
                message = "Admin dashboard verileri",
                stats = new
                {
                    users = 124,
                    matches = 23,
                    pendingPayments = 7
                }
            });
        }

        [HttpGet("test")]
        public IActionResult AdminTest()
        {
            return Ok("Bu sadece admin'lere özel bir test endpoint'idir.");
        }
    }
}
