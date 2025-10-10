using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Event;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MatchController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public MatchController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // GET: /api/Match
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventListDto>>> List(CancellationToken ct)
    {
        var list = await _db.Events
            .AsNoTracking()
            .Where(e => e.Type == EventType.Match)
            .OrderByDescending(e => e.StartAt)
            .ProjectTo<EventListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    // GET: /api/Match/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDetailDto>> Get(int id, CancellationToken ct)
    {
        var ev = await _db.Events
            .AsNoTracking()
            .Include(e => e.MatchDetail)
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == id && e.Type == EventType.Match, ct);

        if (ev is null) return NotFound();

        var dto = _mapper.Map<EventDetailDto>(ev);
        return Ok(dto);
    }

    // POST: /api/Match
    [HttpPost]
    [Obsolete("Use POST /api/Event with Type=Match")]
    public IActionResult CreateDeprecated()
    {
        return StatusCode(StatusCodes.Status410Gone, new
        {
            message = "Bu uç kullanımdan kalktı. Lütfen POST /api/Event ile (Type=Match) oluşturun."
        });
    }

    // PUT: /api/Match/{id}
    [HttpPut("{id:int}")]
    [Obsolete("Use PUT /api/Event/{id} with Type=Match")]
    public IActionResult UpdateDeprecated(int id)
    {
        return StatusCode(StatusCodes.Status410Gone, new
        {
            message = "Bu uç kullanımdan kalktı. Lütfen PUT /api/Event/{id} ile (Type=Match) güncelleyin."
        });
    }

    // DELETE: /api/Match/{id}
    [HttpDelete("{id:int}")]
    [Obsolete("Use DELETE /api/Event/{id}")]
    public IActionResult DeleteDeprecated(int id)
    {
        return StatusCode(StatusCodes.Status410Gone, new
        {
            message = "Bu uç kullanımdan kalktı. Lütfen DELETE /api/Event/{id} kullanın."
        });
    }
}
