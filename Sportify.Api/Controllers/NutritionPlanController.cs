using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Nutrition;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class NutritionPlanController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public NutritionPlanController(AppDbContext db, IMapper mapper, IWebHostEnvironment env)
    {
        _db = db; 
        _mapper = mapper;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NutritionPlanListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.NutritionPlans
            .AsNoTracking()
            .OrderByDescending(x => x.UploadedAt)
            .ProjectTo<NutritionPlanListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NutritionPlanDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.NutritionPlans
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<NutritionPlanDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<NutritionPlanDetailDto>> Create(NutritionPlanCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.NutritionPlan>(input);
        _db.NutritionPlans.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<NutritionPlanDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NutritionPlanUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.NutritionPlans.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.NutritionPlans.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.NutritionPlans.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<NutritionPlanDetailDto>> Upload([FromForm] NutritionPlanUploadDto input, CancellationToken ct)
    {
        if (input.PdfFile is null || input.PdfFile.Length == 0)
            return BadRequest("Dosya boş.");

        var root = _env.WebRootPath ?? _env.ContentRootPath;
        var uploadDir = Path.Combine(root, "uploads", "nutrition");
        Directory.CreateDirectory(uploadDir);

        var safeName = $"{Guid.NewGuid()}_{Path.GetFileName(input.PdfFile.FileName)}";
        var physicalPath = Path.Combine(uploadDir, safeName);
        await using (var fs = System.IO.File.Create(physicalPath))
            await input.PdfFile.CopyToAsync(fs, ct);

        var relativePath = $"/uploads/nutrition/{safeName}";

        var entity = new Domain.Entities.NutritionPlan
        {
            Team = input.Team,
            FilePath = relativePath,
            StartDate = input.StartDate,
            EndDate = input.EndDate,
            UploadedAt = DateTime.UtcNow
        };

        _db.NutritionPlans.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<NutritionPlanDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }
}
