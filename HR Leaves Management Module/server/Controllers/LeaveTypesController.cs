using HrLeaves.Api.Dtos;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leave-types")]
public sealed class LeaveTypesController(ILeaveTypeService leaveTypes) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LeaveTypeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LeaveTypeDto>>> Get() => Ok(await leaveTypes.GetAsync());

    [HttpPost]
    [ProducesResponseType<LeaveTypeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiError>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveTypeDto>> Create(UpsertLeaveTypeRequest request)
    {
        try
        {
            var created = await leaveTypes.CreateAsync(request);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (Exception ex) when (ex is InvalidOperationException or Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<LeaveTypeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiError>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveTypeDto>> Update(int id, UpsertLeaveTypeRequest request)
    {
        try
        {
            return Ok(await leaveTypes.UpdateAsync(id, request));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }
}
