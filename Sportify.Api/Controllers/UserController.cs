using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Auth;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = Policies.AdminOrCoach)]
    public class UserController(AppDbContext _dbContext, IMapper _mapper) : ControllerBase
    {
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var email = User.GetEmail();
            var idRaw = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Ok(new
            {
                userId = idRaw,
                email,
                roles = new
                {
                    admin = User.IsAdmin(),
                    coach = User.IsCoach(),
                    student = User.IsStudent()
                }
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
        [Authorize]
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
        [Authorize]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest dto, [FromServices] IMapper mapper)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var username = !string.IsNullOrWhiteSpace(dto.Email) && dto.Email!.Contains('@')
                ? dto.Email.Split('@', 2)[0]
                : Guid.NewGuid().ToString("N");

            var student = mapper.Map<User>(dto);

            student.Username = username;
            student.Role = RoleNames.Student;
            student.IsActive = true;
            student.RegistrationDate = DateTime.UtcNow;

            student.Email ??= string.Empty;
            student.Phone ??= string.Empty;
            student.Team ??= string.Empty;
            student.Address ??= string.Empty;
            student.FatherName ??= string.Empty;
            student.FatherPhone ??= string.Empty;
            student.FatherEmail ??= string.Empty;
            student.MotherName ??= string.Empty;
            student.MotherPhone ??= string.Empty;
            student.MotherEmail ??= string.Empty;

            _dbContext.Users.Add(student);
            await _dbContext.SaveChangesAsync();

            return Ok(new { student.Id });
        }


        [HttpPut("{id}/assign-class/{classId}")]
        [Authorize]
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
