using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Api.DTOs.Payment;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;
using Sportify.Infrastructure.Persistence;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PaymentController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public PaymentController(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentListDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Set<Payment>()
            .AsNoTracking()
            .OrderByDescending(x => x.Id) 
            .ProjectTo<PaymentListDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentDetailDto>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Set<Payment>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .ProjectTo<PaymentDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentDetailDto>> Create(PaymentCreateDto input, CancellationToken ct)
    {
        var entity = _mapper.Map<Payment>(input);
        _db.Set<Payment>().Add(entity);
        await _db.SaveChangesAsync(ct);

        var dto = _mapper.Map<PaymentDetailDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PaymentUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var entity = await _db.Set<Payment>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _mapper.Map(input, entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Set<Payment>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Set<Payment>().Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("students/{classId:int}")]
    public async Task<ActionResult<IEnumerable<UserMiniDto>>> GetStudentsForPayments(int classId, CancellationToken ct)
    {
        var list = await _db.Users
            .AsNoTracking()
            .Where(u => u.ClassId == classId)
            .OrderBy(u => u.Username)
            .Select(u => new UserMiniDto
            {
                Id = u.Id,
                DisplayName = string.IsNullOrWhiteSpace(u.Username) ? u.Email : u.Username,
                ClassId = u.ClassId
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("by-student")]
    public async Task<ActionResult<PaymentMonthlyListDto>> GetByStudent(
        [FromQuery] int studentId,
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken ct)
    {
        if (studentId <= 0) return BadRequest("studentId gerekli.");

        var query = _db.Set<Payment>()
            .AsNoTracking()
            .Where(p => p.StudentId == studentId);

        int usedYear, usedMonth;
        DateTime start, end;

        if (year.HasValue)
        {
            usedYear = year.Value;
            usedMonth = month.GetValueOrDefault(1);
            start = new DateTime(usedYear, usedMonth, 1, 0, 0, 0, DateTimeKind.Utc);
            end = (month.HasValue ? start.AddMonths(1) : new DateTime(usedYear + 1, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            query = query.Where(p => p.DateUtc >= start && p.DateUtc < end);
        }
        else
        {
            var now = DateTime.UtcNow;
            usedYear = now.Year;
            usedMonth = now.Month;
            start = new DateTime(usedYear, usedMonth, 1, 0, 0, 0, DateTimeKind.Utc);
            end = start.AddMonths(1);
            query = query.Where(p => p.DateUtc >= start && p.DateUtc < end);
        }

        var items = await query
            .OrderByDescending(p => p.Id)
            .ProjectTo<PaymentMonthlyListItemDto>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);

        var result = new PaymentMonthlyListDto
        {
            StudentId = studentId,
            Year = usedYear,
            Month = usedMonth,
            Total = items.Sum(i => i.Amount),
            Items = items
        };

        return Ok(result);
    }
}
