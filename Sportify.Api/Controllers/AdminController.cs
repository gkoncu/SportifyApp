using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Sportify.Api.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [Route("api/[controller]")]
    [ApiController]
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
