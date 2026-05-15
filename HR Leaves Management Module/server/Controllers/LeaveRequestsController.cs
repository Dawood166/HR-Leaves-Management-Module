using System.Text;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using HrLeaves.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/leave-requests")]
public sealed class LeaveRequestsController(ILeaveRequestService leaveRequests) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LeaveRequestDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> Search(
        [FromQuery] int? employeeId,
        [FromQuery] LeaveRequestStatus? status,
        [FromQuery] int? leaveTypeId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? sort) =>
        Ok(await leaveRequests.SearchAsync(employeeId, status, leaveTypeId, from, to, sort));

    [HttpPost]
    [ProducesResponseType<LeaveRequestDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiError>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeaveRequestDto>> Create(CreateLeaveRequest request)
    {
        try
        {
            var created = await leaveRequests.CreateAsync(request);
            return CreatedAtAction(nameof(Search), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<LeaveRequestDto>> Approve(int id) => await Execute(() => leaveRequests.ApproveAsync(id));

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<LeaveRequestDto>> Reject(int id, RejectLeaveRequest request) => await Execute(() => leaveRequests.RejectAsync(id, request.Comment));

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<LeaveRequestDto>> Cancel(int id) => await Execute(() => leaveRequests.CancelAsync(id));

    [HttpPost("bulk-decision")]
    public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> BulkDecision(BulkDecisionRequest request)
    {
        try
        {
            return Ok(await leaveRequests.BulkDecisionAsync(request));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] int? employeeId,
        [FromQuery] LeaveRequestStatus? status,
        [FromQuery] int? leaveTypeId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var rows = await leaveRequests.SearchAsync(employeeId, status, leaveTypeId, from, to, "start-desc");
        var csv = new StringBuilder("Id,Employee,LeaveType,StartDate,EndDate,Days,Status,Reason\r\n");
        foreach (var row in rows)
        {
            csv.AppendLine(string.Join(',',
                row.Id,
                Escape(row.EmployeeName),
                Escape(row.LeaveTypeName),
                row.StartDate.ToString("yyyy-MM-dd"),
                row.EndDate.ToString("yyyy-MM-dd"),
                row.DaysRequested,
                row.Status,
                Escape(row.Reason)));
        }

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "leave-requests.csv");
    }

    private async Task<ActionResult<LeaveRequestDto>> Execute(Func<Task<LeaveRequestDto>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiError(ex.Message));
        }
    }

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
