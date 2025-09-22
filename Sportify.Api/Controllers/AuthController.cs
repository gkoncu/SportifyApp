using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sportify.Api.DTOs.Auth;
using Sportify.Api.Identity;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserManager<ApplicationUser> _userManager, IConfiguration _config) : ControllerBase
    {

        //[HttpPost("register")]
        //public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        //{
        //    var user = new ApplicationUser
        //    {
        //        Email = request.Email,
        //        UserName = request.Email,
        //        PhoneNumber = request.PhoneNumber
        //    };
        //    var result = await _userManager.CreateAsync(user, request.Password);

        //    if (!result.Succeeded)
        //        return BadRequest(result.Errors);

        //    await _userManager.AddToRoleAsync(user, "user");

        //    return Ok("Kayıt başarılı.");
        //}

        [HttpPost("register")]
        [Authorize(Policy = Policies.AdminOrCoach)]
        public async Task<ActionResult<RegisterResult>> Register([FromBody] RegisterRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var callerIsAdmin = User.IsInRole(RoleNames.Admin);
            var callerIsCoach = User.IsInRole(RoleNames.Coach);

            var targetRole = (request.Role ?? "").Trim().ToLower();
            if (targetRole is not (RoleNames.Admin or RoleNames.Coach or RoleNames.Student))
                return BadRequest(new { error = "Desteklenmeyen rol. (admin|coach|student)" });

            if (callerIsCoach && targetRole is not RoleNames.Student)
                return Forbid();

            var phoneExists = await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, ct);
            if (phoneExists)
                return Conflict(new { error = "Bu telefon numarası zaten kayıtlı." });

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                UserName = request.Email,
                EmailConfirmed = false,
                PhoneNumberConfirmed = false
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
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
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
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);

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
                Expires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiresInMinutes"]!)),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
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
