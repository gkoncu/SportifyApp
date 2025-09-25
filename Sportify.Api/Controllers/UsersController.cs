using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.User;
using Sportify.Infrastructure.Persistence;
using Sportify.Infrastructure.Security;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) { _db = db; }

    [HttpGet("by-class/{classId:int}")]
    public async Task<ActionResult<List<UserMiniDto>>> GetByClass(int classId, CancellationToken ct)
    {
        var cls = await _db.Classes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == classId, ct);
        if (cls is null) return NotFound();

        if (User.IsCoach())
        {
            var me = User.GetUserId();
            if (me is null) return Forbid();
            if (cls.CoachId != me) return Forbid();
        }

        var list = await _db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId)
            .OrderBy(u =>
                !string.IsNullOrWhiteSpace(u.StudentName) ? u.StudentName :
                !string.IsNullOrWhiteSpace(u.Email) ? u.Email :
                                                            u.Username)
            .Select(u => new UserMiniDto
            {
                Id = u.Id,
                DisplayName =
                    !string.IsNullOrWhiteSpace(u.StudentName) ? u.StudentName :
                    !string.IsNullOrWhiteSpace(u.Email) ? u.Email :
                                                                 "-",
                ClassId = u.ClassId
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDetailDto>> GetOne(int id, CancellationToken ct)
    {
        var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (u is null) return NotFound();

        var dto = new UserDetailDto
        {
            Id = u.Id,
            Email = u.Email,
            Phone = u.Phone,
            Address = u.Address,
            Team = u.Team,
            StudentName = u.StudentName,
            StudentAge = u.StudentAge,
            FatherName = u.FatherName,
            //FatherPhone = u.FatherPhone,
            //FatherEmail = u.FatherEmail,
            MotherName = u.MotherName,
            //MotherPhone = u.MotherPhone,
            //MotherEmail = u.MotherEmail,
            ClassId = u.ClassId
        };
        return Ok(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest req, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (u is null) return NotFound();

        var fullName = $"{req.FirstName?.Trim()} {req.LastName?.Trim()}".Trim();
        if (string.IsNullOrWhiteSpace(fullName))
            return BadRequest(new { error = "FirstName/LastName zorunlu." });

        u.StudentName = fullName;
        u.StudentAge = req.StudentAge;

        u.Team = req.Team ?? "";
        u.Address = req.Address ?? u.Address;

        u.FatherName = req.FatherName ?? u.FatherName;
        //u.FatherPhone = req.FatherPhone ?? u.FatherPhone;
        //u.FatherEmail = req.FatherEmail ?? u.FatherEmail;

        u.MotherName = req.MotherName ?? u.MotherName;
        //u.MotherPhone = req.MotherPhone ?? u.MotherPhone;
        //u.MotherEmail = req.MotherEmail ?? u.MotherEmail;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}


