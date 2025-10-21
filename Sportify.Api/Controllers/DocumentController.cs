using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Document;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using System.Security.Claims;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class DocumentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public DocumentController(AppDbContext db, IMapper mapper, IWebHostEnvironment env)
    {
        _db = db;
        _mapper = mapper;
        _env = env;
    }

    private bool IsInRole(string role) => User.IsInRole(role);

    private int? CurrentUserIdInt
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            return int.TryParse(raw, out var id) ? id : (int?)null;
        }
    }

    private Guid CurrentUserIdGuid
    {
        get
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(raw, out var g) ? g : Guid.Empty;
        }
    }

    private async Task<bool> CanAccessStudentAsync(int studentId, CancellationToken ct)
    {
        if (IsInRole(RoleNames.Admin)) return true;

        if (IsInRole(RoleNames.Student))
            return CurrentUserIdInt.HasValue && CurrentUserIdInt.Value == studentId;

        if (IsInRole(RoleNames.Coach))
        {
            var coachId = CurrentUserIdGuid;
            if (coachId == Guid.Empty) return false;

            var clsId = await _db.Students.AsNoTracking()
                                       .Where(u => u.Id == studentId)
                                       .Select(u => u.ClassId)
                                       .FirstOrDefaultAsync(ct);

            if (!clsId.HasValue) return false;

            return await _db.Classes.AsNoTracking()
                                    .AnyAsync(c => c.Id == clsId.Value && c.CoachId == coachId, ct);
        }

        return false;
    }

    // GET /api/Document
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentListDto>>> GetAll(CancellationToken ct)
    {
        IQueryable<Domain.Entities.Document> q = _db.Documents.AsNoTracking();

        if (IsInRole(RoleNames.Admin))
        {
        }
        else if (IsInRole(RoleNames.Student))
        {
            var me = CurrentUserIdInt;
            if (!me.HasValue) return Forbid();
            q = q.Where(d => d.StudentId == me.Value);
        }
        else if (IsInRole(RoleNames.Coach))
        {
            var me = CurrentUserIdGuid;
            if (me == Guid.Empty) return Forbid();

            q = from d in _db.Documents.AsNoTracking()
                join u in _db.Students.AsNoTracking() on d.StudentId equals u.Id
                join c in _db.Classes.AsNoTracking() on u.ClassId equals c.Id
                where c.CoachId == me
                select d;
        }
        else
        {
            return Forbid();
        }

        var list = await q.OrderByDescending(x => x.UploadDateUtc)
                          .ProjectTo<DocumentListDto>(_mapper.ConfigurationProvider)
                          .ToListAsync(ct);

        return Ok(list);
    }

    // GET /api/Document/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DocumentDetailDto>> GetById(int id, CancellationToken ct)
    {
        var entity = await _db.Documents.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await CanAccessStudentAsync(entity.StudentId, ct)) return Forbid();

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Document
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<DocumentDetailDto>> Create(DocumentCreateDto input, CancellationToken ct)
    {
        if (!await CanAccessStudentAsync(input.UserId, ct)) return Forbid();

        var entity = _mapper.Map<Domain.Entities.Document>(input);
        _db.Documents.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    // PUT /api/Document/{id}
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, DocumentUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();

        var entity = await _db.Documents.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await CanAccessStudentAsync(entity.StudentId, ct)) return Forbid();
        if (input.UserId != entity.StudentId) return BadRequest("UserId değiştirilemez.");

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/Document/{id}
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Documents.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (!await CanAccessStudentAsync(entity.StudentId, ct)) return Forbid();

        _db.Documents.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/Document/upload  (multipart/form-data)
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [Authorize]
    public async Task<ActionResult<DocumentDetailDto>> Upload([FromForm] DocumentUploadDto input, CancellationToken ct)
    {
        if (input.File is null || input.File.Length == 0)
            return BadRequest("Dosya boş.");

        if (!await CanAccessStudentAsync(input.UserId, ct)) return Forbid();

        var root = _env.WebRootPath ?? _env.ContentRootPath;
        var uploadDir = Path.Combine(root, "uploads", "documents");
        Directory.CreateDirectory(uploadDir);

        var safeName = $"{Guid.NewGuid()}_{Path.GetFileName(input.File.FileName)}";
        var physicalPath = Path.Combine(uploadDir, safeName);

        await using (var fs = System.IO.File.Create(physicalPath))
            await input.File.CopyToAsync(fs, ct);

        var relativePath = $"/uploads/documents/{safeName}";

        var entity = new Domain.Entities.Document
        {
            StudentId = input.UserId,
            FileName = input.File.FileName,
            FilePath = relativePath,
            FileType = input.File.ContentType ?? "",
            UploadDateUtc = DateTime.UtcNow
        };

        _db.Documents.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }
}
