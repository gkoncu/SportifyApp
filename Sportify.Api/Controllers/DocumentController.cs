using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Document;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class DocumentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public DocumentController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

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
}
