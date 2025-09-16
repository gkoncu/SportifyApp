using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Document;
using Sportify.Infrastructure.Persistence;
using System.Diagnostics;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class DocumentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public DocumentController(AppDbContext db, IMapper mapper, IWebHostEnvironment env) { _db = db; _mapper = mapper; _env = env; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DocumentListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Documents
            .AsNoTracking()
            .OrderByDescending(x => x.UploadDate)
            .ProjectTo<DocumentListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DocumentDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Documents
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<DocumentDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<DocumentDetailDto>> Create(DocumentCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Domain.Entities.Document>(input);
        _db.Documents.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DocumentUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Documents.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Documents.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Documents.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<DocumentDetailDto>> Upload([FromForm] DocumentUploadDto input, CancellationToken ct)
    {
        if (input.File is null || input.File.Length == 0)
            return BadRequest("Dosya boş.");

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
            UserId = input.UserId,
            FileName = input.File.FileName,
            FilePath = relativePath,
            FileType = input.File.ContentType,
            UploadDate = DateTime.UtcNow
        };

        _db.Documents.Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<DocumentDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }
}
