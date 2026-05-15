using HrLeaves.Api.Dtos;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leave-balances")]
public sealed class LeaveBalancesController(ISettlementService settlements) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LeaveBalanceDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LeaveBalanceDto>>> Get([FromQuery] int? employeeId) =>
        Ok(await settlements.GetBalancesAsync(employeeId));
}
