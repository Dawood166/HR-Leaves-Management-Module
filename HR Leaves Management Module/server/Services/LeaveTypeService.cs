using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Services;

public sealed class LeaveTypeService(LeaveDbContext db) : ILeaveTypeService
{
    public async Task<IReadOnlyList<LeaveTypeDto>> GetAsync() =>
        await db.LeaveTypes.AsNoTracking().OrderBy(x => x.Name).Select(x => x.ToDto()).ToListAsync();

    public async Task<LeaveTypeDto> CreateAsync(UpsertLeaveTypeRequest request)
    {
        var type = new LeaveType
        {
            Name = request.Name.Trim(),
            DefaultDays = request.DefaultDays,
            IsAccrued = request.IsAccrued,
            AccrualRatePerMonth = request.AccrualRatePerMonth,
            IsActive = request.IsActive
        };

        db.LeaveTypes.Add(type);
        await db.SaveChangesAsync();
        return type.ToDto();
    }

    public async Task<LeaveTypeDto> UpdateAsync(int id, UpsertLeaveTypeRequest request)
    {
        var type = await db.LeaveTypes.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new InvalidOperationException("Leave type not found.");
        type.Name = request.Name.Trim();
        type.DefaultDays = request.DefaultDays;
        type.IsAccrued = request.IsAccrued;
        type.AccrualRatePerMonth = request.AccrualRatePerMonth;
        type.IsActive = request.IsActive;
        await db.SaveChangesAsync();
        return type.ToDto();
    }
}

public static class LeaveTypeMappings
{
    public static LeaveTypeDto ToDto(this LeaveType type) =>
        new(type.Id, type.Name, type.DefaultDays, type.IsAccrued, type.AccrualRatePerMonth, type.IsActive);
}
