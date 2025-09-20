using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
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

        [Authorize(Roles = RoleNames.Admin)]
        [HttpGet("test-admin")]
        public IActionResult AdminTest()
        {
            return Ok("Bu sadece admin'lere özel bir test endpoint'idir.");
        }

        [Authorize(Roles = RoleNames.Coach)]
        [HttpGet("test-coach")]
        public IActionResult CoachTest()
        {
            return Ok("Bu sadece coach'lara özel bir test endpoint'idir.");
        }
    }
}
