using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;
using Sportify.Application.Services.Attendance;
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
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IAttendanceSyncService _attendanceSyncService;

        public UserController(AppDbContext dbContext, IMapper mapper, IAttendanceSyncService attendanceSyncService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _attendanceSyncService = attendanceSyncService;
        }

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
            var q = _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role == RoleNames.Student);

            if (User.IsCoach())
            {
                var me = User.GetUserId();
                if (me is null) return Forbid();

                q = q.Where(u => u.Class != null && u.Class.CoachId == me);
            }

            var students = await q
                .Select(u => new
                {
                    u.Id,
                    FullName = u.FullName ?? "(Ad belirtilmemiş)"
                })
                .ToListAsync();

            return Ok(students);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var u = await _dbContext.Users
                .Include(x => x.Class)
                .FirstOrDefaultAsync(x => x.Id == id && x.Role == RoleNames.Student, ct);

            if (u is null) return NotFound();

            if (User.IsCoach())
            {
                var me = User.GetUserId();
                if (me is null || u.Class == null || u.Class.CoachId != me)
                    return Forbid();
            }

            var dto = new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.FullName,
                u.Email,
                u.Phone,
                u.Address,
                u.Team,
                u.StudentAge,
                u.FatherName,
                u.FatherPhone,
                u.FatherEmail,
                u.MotherName,
                u.MotherPhone,
                u.MotherEmail,
                u.ClassId
            };

            return Ok(dto);
        }

        [HttpPost("create-student")]
        [Authorize]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var username = !string.IsNullOrWhiteSpace(dto.Email) && dto.Email!.Contains('@')
                ? dto.Email.Split('@', 2)[0]
                : Guid.NewGuid().ToString("N");

            var student = _mapper.Map<User>(dto);

            student.Username = username;
            student.Role = RoleNames.Student;
            student.IsActive = true;
            student.RegistrationDate = DateTime.UtcNow;
            student.Email ??= string.Empty;
            student.Phone ??= string.Empty;
            student.Team ??= null;
            student.Address ??= null;

            _dbContext.Users.Add(student);
            await _dbContext.SaveChangesAsync();

            return Ok(new { student.Id });
        }

        [HttpPut("{id}/assign-class/{classId}")]
        [Authorize]
        public async Task<IActionResult> AssignClassToStudent(int id, int classId, CancellationToken ct)
        {
            var student = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == RoleNames.Student, ct);

            if (student is null)
                return NotFound("Öğrenci bulunamadı.");

            var previousClassId = student.ClassId;

            var targetClass = await _dbContext.Classes
                .AsNoTracking()
                .Where(c => c.Id == classId && c.IsActive)
                .Select(c => new { c.Id, c.CoachId })
                .FirstOrDefaultAsync(ct);

            if (targetClass is null)
                return NotFound("Sınıf bulunamadı.");

            if (User.IsCoach())
            {
                var me = User.GetUserId();
                if (me is null)
                    return Forbid();

                if (targetClass.CoachId != me)
                    return Forbid();

                if (previousClassId.HasValue)
                {
                    var previousCoach = await _dbContext.Classes
                        .AsNoTracking()
                        .Where(c => c.Id == previousClassId.Value)
                        .Select(c => c.CoachId)
                        .FirstOrDefaultAsync(ct);

                    if (previousCoach.HasValue && previousCoach.Value != me)
                        return Forbid();
                }
            }

            student.ClassId = classId;
            await _dbContext.SaveChangesAsync(ct);

            if (previousClassId.HasValue && previousClassId.Value != classId)
            {
                await _attendanceSyncService.RemoveStudentFutureAttendanceAsync(student.Id, previousClassId.Value, ct);
            }

            if (student.IsActive)
            {
                await _attendanceSyncService.EnsureStudentFutureAttendanceAsync(student.Id, classId, ct);
            }

            return Ok(new
            {
                message = "Öğrencinin sınıfı başarıyla güncellendi.",
                student.Id,
                student.FullName,
                NewClassId = student.ClassId
            });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> DeleteStudent(int id, CancellationToken ct)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (user is null) return NotFound();

            if (!string.Equals(user.Role, RoleNames.Student, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { error = "Bu uç yalnız öğrenci kayıtlarını silebilir." });

            var att = await _dbContext.Attendances.Where(a => a.StudentId == id).ToListAsync(ct);
            if (att.Count > 0) _dbContext.Attendances.RemoveRange(att);

            var docs = await _dbContext.Documents.Where(d => d.UserId == id).ToListAsync(ct);
            if (docs.Count > 0) _dbContext.Documents.RemoveRange(docs);

            var prog = await _dbContext.Progresses.Where(p => p.UserId == id).ToListAsync(ct);
            if (prog.Count > 0) _dbContext.Progresses.RemoveRange(prog);

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync(ct);

            return NoContent();
        }

    }
}
