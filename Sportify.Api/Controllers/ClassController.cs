using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Domain.Entities;
using Sportify.Application.Services.Common;
using Sportify.Shared.Constants;
using Microsoft.EntityFrameworkCore;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class ClassController(ICrudService<ClassEntity> service, AppDbContext _dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var classes = await _dbContext.Classes
            .Include(c => c.Students)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.CreatedAt,
                StudentCount = c.Students.Count,
                Students = c.Students.Select(s => new
                {
                    s.Id,
                    s.StudentName,
                    s.Username
                })
            })
            .ToListAsync();

        return Ok(classes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var classDetail = await _dbContext.Classes
            .Include(c => c.Students)
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.CreatedAt,
                StudentCount = c.Students.Count,
                Students = c.Students.Select(s => new
                {
                    s.Id,
                    s.StudentName,
                    s.Username
                })
            })
            .FirstOrDefaultAsync();

        if (classDetail is null)
            return NotFound();

        return Ok(classDetail);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClassEntity entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        var result = await service.CreateAsync(entity);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClassEntity entity)
    {
        var result = await service.UpdateAsync(id, entity);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await service.DeleteAsync(id);
        return result ? Ok() : NotFound();
    }

    [HttpGet("{id}/students")]
    public async Task<IActionResult> GetAssignedStudents(int id)
    {
        var students = await _dbContext.Users
            .Where(u => u.ClassId == id && u.Role == RoleNames.Student)
            .Select(u => new
            {
                u.Id,
                u.Username,
                FullName = u.StudentName ?? "(İsim yok)"
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpPost("{id}/assign-students")]
    public async Task<IActionResult> AssignStudentsToClass(int id, [FromBody] List<int> studentIds)
    {
        var students = await _dbContext.Users
            .Where(u => studentIds.Contains(u.Id) && u.Role == RoleNames.Student)
            .ToListAsync();

        foreach (var student in students)
        {
            student.ClassId = id;
        }

        await _dbContext.SaveChangesAsync();

        return Ok(new
        {
            message = "Öğrenciler başarıyla sınıfa atandı.",
            count = students.Count
        });
    }

}
