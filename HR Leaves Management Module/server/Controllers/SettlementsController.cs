using HrLeaves.Api.Dtos;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/settlements")]
public sealed class SettlementsController(ISettlementService settlements) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SettlementDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SettlementDto>>> Get([FromQuery] int? employeeId) =>
        Ok(await settlements.GetSettlementsAsync(employeeId));

    [HttpPost]
    [ProducesResponseType<SettlementDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiError>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SettlementDto>> Create(CreateSettlementRequest request)
    {
        try
        {
            var created = await settlements.CreateAsync(request);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }
}
