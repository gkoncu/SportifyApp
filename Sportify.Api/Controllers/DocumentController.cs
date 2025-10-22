using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Document;
using Sportify.Api.Security;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class DocumentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;
    private readonly IUserContext _userCtx;

    public DocumentController(AppDbContext db, IMapper mapper, IWebHostEnvironment env, IUserContext userCtx)
    {
        _db = db;
        _mapper = mapper;
        _env = env;
        _userCtx = userCtx;
    }

    // GET /api/Document
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentListDto>>> GetAll(CancellationToken ct)
    {
        IQueryable<Domain.Entities.Document> q = _db.Documents.AsNoTracking();

        if (_userCtx.IsAdmin(User))
        {
        }
        else if (_userCtx.IsStudent(User))
        {
            var sid = await _userCtx.GetCurrentStudentIdAsync(User, ct);
            if (!sid.HasValue) return Forbid();
            q = q.Where(d => d.StudentId == sid.Value);
        }
        else if (_userCtx.IsCoach(User))
        {
            var coachId = _userCtx.GetUserIdAsGuid(User);
            if (!coachId.HasValue) return Forbid();

            q = _userCtx.FilterByCoach(q, d => d.StudentId, coachId.Value);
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

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return Ok(dto);
    }

    // POST /api/Document
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<DocumentDetailDto>> Create(DocumentCreateDto input, CancellationToken ct)
    {
        if (!await _userCtx.CanAccessStudentAsync(User, input.UserId, ct))
            return Forbid();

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

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

        if (input.UserId != entity.StudentId)
            return BadRequest("UserId değiştirilemez.");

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

        if (!await _userCtx.CanAccessStudentAsync(User, entity.StudentId, ct))
            return Forbid();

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

        if (!await _userCtx.CanAccessStudentAsync(User, input.UserId, ct))
            return Forbid();

        var root = _env.WebRootPath ?? _env.ContentRootPath;
        var uploadDir = Path.Combine(root, "uploads", "documents", input.UserId.ToString());
        Directory.CreateDirectory(uploadDir);

        var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(input.File.FileName)}";
        var physicalPath = Path.Combine(uploadDir, safeName);

        await using (var fs = System.IO.File.Create(physicalPath))
            await input.File.CopyToAsync(fs, ct);

        var relativePath = $"/uploads/documents/{input.UserId}/{safeName}";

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
