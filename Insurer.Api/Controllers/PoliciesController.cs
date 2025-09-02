using Insurer.Application.Common;
using Insurer.Application.DTOs;
using Insurer.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Uncomment to require JWT auth for all Policies endpoints
[AllowAnonymous] // Explicitly allow anonymous access during early development
public class PoliciesController : ControllerBase
{
    private readonly IPolicyService _service;

    public PoliciesController(IPolicyService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<PolicyListItemDto>>> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await _service.GetPoliciesAsync(pageNumber, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<PolicyDetailDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetPolicyAsync(id, ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult> Create([FromBody] PolicyCreateDto dto, CancellationToken ct)
    {
        if (dto.EffectiveDate >= dto.ExpiryDate)
        {
            ModelState.AddModelError(nameof(dto.ExpiryDate), "ExpiryDate must be after EffectiveDate");
            return ValidationProblem(ModelState);
        }

        var id = await _service.CreatePolicyAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult> Update(int id, [FromBody] PolicyUpdateDto dto, CancellationToken ct)
    {
        if (dto.EffectiveDate >= dto.ExpiryDate)
        {
            ModelState.AddModelError(nameof(dto.ExpiryDate), "ExpiryDate must be after EffectiveDate");
            return ValidationProblem(ModelState);
        }

        var updated = await _service.UpdatePolicyAsync(id, dto, ct);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _service.DeletePolicyAsync(id, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
