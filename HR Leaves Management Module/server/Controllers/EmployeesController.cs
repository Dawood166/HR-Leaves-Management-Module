using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmployeesController(LeaveDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<EmployeeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> Get()
    {
        var employees = await db.Employees
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .Select(x => new EmployeeDto(x.Id, x.FullName, x.Email, x.Department, x.HireDate))
            .ToListAsync();
        return Ok(employees);
    }
}
