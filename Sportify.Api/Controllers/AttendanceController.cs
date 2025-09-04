using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class AttendanceController(AppDbContext _db) : ControllerBase
{
    [HttpGet("by-class/{classId}/today")]
    public async Task<IActionResult> GetTodayByClass(int classId)
    {
        var today = DateTime.UtcNow.Date;

        var students = await _db.Users
            .Where(u => u.ClassId == classId && u.Role == RoleNames.Student)
            .Select(u => new { u.Id, FullName = u.StudentName })
            .ToListAsync();

        var marked = await _db.Attendances
            .Where(a => a.ClassId == classId && a.DateUtc == today)
            .ToListAsync();

        var result = students
            .Select(s => new
            {
                studentId = s.Id,
                fullName = s.FullName ?? "(Ad belirtilmemiş)",
                present = marked.Any(m => m.StudentId == s.Id && m.Present)
            })
            .OrderBy(x => x.fullName)
            .ToList();

        return Ok(result);
    }

    public sealed class AttendanceMarkRequest
    {
        public int ClassId { get; set; }
        public DateTime? DateUtc { get; set; } 
        public List<int> PresentIds { get; set; } = new();
    }

    [HttpPost("mark")]
    public async Task<IActionResult> Mark([FromBody] AttendanceMarkRequest req)
    {
        var date = (req.DateUtc ?? DateTime.UtcNow).Date;

        var old = _db.Attendances.Where(a => a.ClassId == req.ClassId && a.DateUtc == date);
        _db.Attendances.RemoveRange(old);

        var entities = req.PresentIds
            .Distinct()
            .Select(id => new Attendance
            {
                ClassId = req.ClassId,
                StudentId = id,
                DateUtc = date,
                Present = true
            });

        await _db.Attendances.AddRangeAsync(entities);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Yoklama kaydedildi.",
            classId = req.ClassId,
            dateUtc = date,
            presentCount = req.PresentIds.Distinct().Count()
        });
    }
}
