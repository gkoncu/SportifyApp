using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Application.Services.Common;
using Sportify.Domain.Entities;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class MatchController(ICrudService<Match> service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await service.GetAllAsync()).OrderByDescending(m => m.MatchDate));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
        => (await service.GetByIdAsync(id)) is Match m
            ? Ok(m)
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Match entity)
    {
        var created = await service.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Match entity)
        => (await service.UpdateAsync(id, entity)) is Match updated
            ? Ok(updated)
            : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id)
            ? NoContent()
            : NotFound();
}
