using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class NutritionPlanController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public NutritionPlanController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.NutritionPlans
            .OrderByDescending(x => x.UploadedAt)
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.NutritionPlans.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] NutritionPlanUploadDto dto)
    {
        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "nutritionplans");
        Directory.CreateDirectory(uploadsRoot);

        var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(dto.PdfFile.FileName)}";
        var fullPath = Path.Combine(uploadsRoot, uniqueName);
        using var fs = System.IO.File.Create(fullPath);
        await dto.PdfFile.CopyToAsync(fs);

        var plan = new NutritionPlan
        {
            Team = dto.Team,
            FilePath = $"uploads/nutritionplans/{uniqueName}",
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UploadedAt = DateTime.UtcNow
        };

        _db.NutritionPlans.Add(plan);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = plan.Id }, plan);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] NutritionPlanUploadDto dto)
    {
        var plan = await _db.NutritionPlans.FindAsync(id);
        if (plan is null) return NotFound();

        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "nutritionplans");
        Directory.CreateDirectory(uploadsRoot);

        var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(dto.PdfFile.FileName)}";
        var fullPath = Path.Combine(uploadsRoot, uniqueName);
        using var fs = System.IO.File.Create(fullPath);
        await dto.PdfFile.CopyToAsync(fs);

        plan.Team = dto.Team;
        plan.FilePath = $"uploads/nutritionplans/{uniqueName}";
        plan.StartDate = dto.StartDate;
        plan.EndDate = dto.EndDate;
        plan.UploadedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(plan);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await _db.NutritionPlans.FindAsync(id);
        if (plan is null) return NotFound();

        _db.NutritionPlans.Remove(plan);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
