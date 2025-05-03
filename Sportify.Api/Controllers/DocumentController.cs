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

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = RoleNames.Admin)]
    public class DocumentController(AppDbContext _db, IWebHostEnvironment _env) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Documents
                .OrderByDescending(x => x.UploadDate)
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doc = await _db.Documents
                .Where(d => d.Id == id)
                .Select(d => new {
                    d.Id,
                    d.UserId,
                    d.FileName,
                    d.FilePath,
                    d.FileType,
                    d.UploadDate
                })
                .FirstOrDefaultAsync();

            return doc is null ? NotFound() : Ok(doc);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] DocumentUploadDto dto)
        {
            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "documents");
            Directory.CreateDirectory(uploadsRoot);

            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(dto.File.FileName)}";
            var fullPath = Path.Combine(uploadsRoot, uniqueName);
            using var fs = System.IO.File.Create(fullPath);
            await dto.File.CopyToAsync(fs);

            var document = new Document
            {
                UserId = dto.UserId,
                FileName = dto.File.FileName,
                FilePath = $"uploads/documents/{uniqueName}",
                FileType = dto.File.ContentType,
                UploadDate = DateTime.UtcNow
            };

            _db.Documents.Add(document);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] DocumentUploadDto dto)
        {
            var document = await _db.Documents.FindAsync(id);
            if (document is null) return NotFound();

            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", "documents");
            Directory.CreateDirectory(uploadsRoot);

            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(dto.File.FileName)}";
            var fullPath = Path.Combine(uploadsRoot, uniqueName);
            using var fs = System.IO.File.Create(fullPath);
            await dto.File.CopyToAsync(fs);

            document.UserId = dto.UserId;
            document.FileName = dto.File.FileName;
            document.FilePath = $"uploads/documents/{uniqueName}";
            document.FileType = dto.File.ContentType;
            document.UploadDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(document);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var document = await _db.Documents.FindAsync(id);
            if (document is null) return NotFound();

            _db.Documents.Remove(document);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
