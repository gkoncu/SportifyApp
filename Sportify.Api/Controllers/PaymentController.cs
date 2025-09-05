using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify.Infrastructure.Persistence;
using Sportify.Shared.Constants;
using Sportify.Domain.Entities;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class PaymentController(AppDbContext db) : ControllerBase
{
    // GET /api/Payments/by-student/5?year=2025&month=9
    [HttpGet("by-student/{studentId}")]
    public async Task<IActionResult> GetByStudentMonth(int studentId, int? year, int? month)
    {
        var now = DateTime.UtcNow;
        var y = year ?? now.Year;
        var m = month ?? now.Month;

        var start = new DateTime(y, m, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var list = await db.Payments
            .Where(p => p.StudentId == studentId && p.DateUtc >= start && p.DateUtc < end)
            .OrderByDescending(p => p.DateUtc)
            .Select(p => new {
                id = p.Id,
                studentId = p.StudentId,
                amount = p.Amount,
                dateUtc = p.DateUtc,
                description = p.Description
            })
            .ToListAsync();

        var total = list.Sum(x => x.amount);

        return Ok(new { items = list, year = y, month = m, total });
    }

    public sealed class PaymentCreateRequest
    {
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? DateUtc { get; set; }
        public string? Description { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PaymentCreateRequest req)
    {
        if (req.StudentId <= 0 || req.Amount <= 0) return BadRequest("StudentId ve Amount zorunludur.");

        var entity = new Payment
        {
            StudentId = req.StudentId,
            Amount = req.Amount,
            DateUtc = (req.DateUtc ?? DateTime.UtcNow).Date,
            Description = req.Description
        };

        await db.Payments.AddAsync(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByStudentMonth),
            new { studentId = entity.StudentId, year = entity.DateUtc.Year, month = entity.DateUtc.Month },
            new { id = entity.Id });
    }
}
