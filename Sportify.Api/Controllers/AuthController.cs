using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sportify.Api.DTOs.Auth;
using Sportify.Api.Identity;
using Sportify.Infrastructure.Auth;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IConfiguration config,
            AppDbContext db)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _config = config;
            _db = db;
        }

        [HttpPost("register")]
        [Authorize(Policy = Policies.AdminOrCoach)]
        public async Task<ActionResult<RegisterResult>> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var callerIsCoach = User.IsInRole(RoleNames.Coach);

            var targetRole = (request.Role ?? "").Trim().ToLower();
            if (targetRole is not (RoleNames.Admin or RoleNames.Coach or RoleNames.Student))
                return BadRequest(new { error = "Desteklenmeyen rol. (admin|coach|student)" });

            if (callerIsCoach && targetRole is not RoleNames.Student)
                return Forbid();

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var phoneExists = await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, ct);
                if (phoneExists)
                    return Conflict(new { error = "Bu telefon numarası zaten kayıtlı." });
            }

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                UserName = request.Email,
                FirstName = request.FirstName ?? "",
                LastName = request.LastName ?? "",
                EmailConfirmed = false,
                PhoneNumberConfirmed = false,
                PhotoUrl = null
            };

            var createRes = await _userManager.CreateAsync(user, request.Password);
            if (!createRes.Succeeded)
                return BadRequest(new { error = string.Join("; ", createRes.Errors.Select(e => e.Description)) });

            var roleRes = await _userManager.AddToRoleAsync(user, targetRole);
            if (!roleRes.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(new { error = string.Join("; ", roleRes.Errors.Select(e => e.Description)) });
            }

            if (targetRole == RoleNames.Student)
            {
                var student = new Domain.Entities.Student
                {
                    AspNetUserId = user.Id.ToString(),
                    FirstName = user.FirstName ?? "",
                    LastName = user.LastName ?? "",
                    Team = null,
                    Branch = null,
                    Tckn = null,
                    DateOfBirth = null,
                    ClassId = null,
                    IsActive = true
                };

                _db.Students.Add(student);
                await _db.SaveChangesAsync(ct);
            }

            return Created(string.Empty, new RegisterResult
            {
                Id = user.Id,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Role = targetRole,
                Username = user.UserName ?? ""
            });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmailOrPhone) || string.IsNullOrWhiteSpace(request.Password))
                return Unauthorized("Geçersiz giriş bilgisi");

            ApplicationUser? user;
            if (request.EmailOrPhone.Contains('@'))
            {
                user = await _userManager.FindByEmailAsync(request.EmailOrPhone);
            }
            else
            {
                user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.EmailOrPhone);
            }

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return Unauthorized("Geçersiz giriş bilgisi");

            var tokenHandler = new JwtSecurityTokenHandler();
            var keyStr = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expiresInMinutes = _config["Jwt:ExpiresInMinutes"];

            if (string.IsNullOrWhiteSpace(keyStr) || string.IsNullOrWhiteSpace(expiresInMinutes))
                return StatusCode(500, "JWT yapılandırması eksik (Jwt:Key / Jwt:ExpiresInMinutes).");

            var key = Encoding.UTF8.GetBytes(keyStr);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? "")
            };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(int.Parse(expiresInMinutes)),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = string.IsNullOrWhiteSpace(issuer) ? null : issuer,
                Audience = string.IsNullOrWhiteSpace(audience) ? null : audience
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new AuthResponse
            {
                Token = tokenHandler.WriteToken(token),
                ExpiresAt = tokenDescriptor.Expires!.Value
            });
        }
    }
}
