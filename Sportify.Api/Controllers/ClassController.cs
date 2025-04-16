using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Linq;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class ClassController(AppDbContext _dbContext) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var classes = await _dbContext.Classes
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(classes);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClassEntity model)
    {
        model.CreatedAt = DateTime.UtcNow;

        _dbContext.Classes.Add(model);
        await _dbContext.SaveChangesAsync();

        return Ok(model);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _dbContext.Classes.FindAsync(id);
        if (item == null) return NotFound();

        _dbContext.Classes.Remove(item);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id}/assign")]
    public async Task<IActionResult> AssignStudents(int id, [FromBody] List<int> studentIds)
    {
        var classEntity = await _dbContext.Classes.FindAsync(id);
        if (classEntity == null)
            return NotFound();

        var studentsToUpdate = await _dbContext.Users
            .Where(u => studentIds.Contains(u.Id) && u.Role == RoleNames.Student)
            .ToListAsync();

        foreach (var student in studentsToUpdate)
        {
            student.ClassId = id;
        }

        var currentlyInClass = await _dbContext.Users
            .Where(u => u.ClassId == id && u.Role == RoleNames.Student && !studentIds.Contains(u.Id))
            .ToListAsync();

        foreach (var user in currentlyInClass)
        {
            user.ClassId = null;
        }

        await _dbContext.SaveChangesAsync();

        return Ok();
    }

}
