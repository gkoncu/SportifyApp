using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportify.Application.Services.Common;
using Sportify.Domain.Entities;
using Sportify.Shared.Constants;

namespace Sportify.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = RoleNames.Admin)]
    public class ProgressController(ICrudService<Progress> service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await service.GetAllAsync();
            var ordered = list.OrderByDescending(p => p.Date);
            return Ok(ordered);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await service.GetByIdAsync(id);
            return item is null
                ? NotFound()
                : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Progress entity)
        {
            var created = await service.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Progress entity)
        {
            var updated = await service.UpdateAsync(id, entity);
            return updated is null
                ? NotFound()
                : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await service.DeleteAsync(id);
            return ok
                ? NoContent()
                : NotFound();
        }
    }
}
