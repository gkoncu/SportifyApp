using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController(AppDbContext _dbContext) : ControllerBase
    {
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.Identity?.Name;
            var role = User.FindFirstValue(ClaimTypes.Role);

            return Ok(new
            {
                userId,
                username,
                role,
                message = "Kullanıcının profil bilgileri"
            });
        }

        [HttpGet("test")]
        public IActionResult UserTest()
        {
            return Ok("Giriş yapmış tüm kullanıcılar bu endpoint'e erişebilir.");
        }

        [HttpGet("students")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _dbContext.Users
                .Where(u => u.Role == RoleNames.Student)
                .Select(u => new
                {
                    u.Id,
                    FullName = u.StudentName ?? "(Ad belirtilmemiş)"
                })
                .ToListAsync();

            return Ok(students);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _dbContext.Users
                .Where(u => u.Id == id && u.Role == RoleNames.Student)
                .Select(u => new
                {
                    u.Id,
                    u.StudentName,
                    u.ClassId
                })
                .FirstOrDefaultAsync();

            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost("create-student")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> CreateStudent([FromBody] User student)
        {
            student.Role = RoleNames.Student;

            _dbContext.Users.Add(student);
            await _dbContext.SaveChangesAsync();

            return Ok(student);
        }

        [HttpPut("{id}/assign-class/{classId}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> AssignClassToStudent(int id, int classId)
        {
            var student = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == RoleNames.Student);

            if (student is null)
                return NotFound("Öğrenci bulunamadı.");

            student.ClassId = classId;
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                message = "Öğrencinin sınıfı başarıyla güncellendi.",
                student.Id,
                student.StudentName,
                NewClassId = student.ClassId
            });
        }

    }
}
