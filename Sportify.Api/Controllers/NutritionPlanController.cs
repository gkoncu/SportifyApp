using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Application.Services.Common;
using Sportify.Domain.Entities;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.Admin)]
public class NutritionPlanController(ICrudService<NutritionPlan> service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok((await service.GetAllAsync()).OrderByDescending(x => x.UploadedAt));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
        => (await service.GetByIdAsync(id)) is NutritionPlan np
            ? Ok(np)
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NutritionPlan entity)
    {
        var created = await service.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] NutritionPlan entity)
        => (await service.UpdateAsync(id, entity)) is NutritionPlan updated
            ? Ok(updated)
            : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id)
            ? NoContent()
            : NotFound();
}
