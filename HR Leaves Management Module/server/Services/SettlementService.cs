using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Services;

public sealed class SettlementService(LeaveDbContext db) : ISettlementService
{
    public async Task<IReadOnlyList<LeaveBalanceDto>> GetBalancesAsync(int? employeeId)
    {
        var query = db.LeaveBalances.Include(x => x.Employee).Include(x => x.LeaveType).AsNoTracking();
        if (employeeId is not null)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        return await query
            .OrderBy(x => x.Employee.FullName)
            .ThenBy(x => x.LeaveType.Name)
            .Select(x => x.ToDto())
            .ToListAsync();
    }

    public async Task<IReadOnlyList<SettlementDto>> GetSettlementsAsync(int? employeeId)
    {
        var query = db.LeaveSettlements.Include(x => x.Employee).Include(x => x.LeaveType).AsNoTracking();
        if (employeeId is not null)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        return await query.OrderByDescending(x => x.CreatedAtUtc).Select(x => x.ToDto()).ToListAsync();
    }

    public async Task<SettlementDto> CreateAsync(CreateSettlementRequest request)
    {
        var balance = await db.LeaveBalances.FirstOrDefaultAsync(x =>
            x.EmployeeId == request.EmployeeId && x.LeaveTypeId == request.LeaveTypeId)
            ?? throw new InvalidOperationException("Leave balance not found.");

        balance.AdjustedDays += request.AdjustmentDays;
        var settlement = new LeaveSettlement
        {
            EmployeeId = request.EmployeeId,
            LeaveTypeId = request.LeaveTypeId,
            AdjustmentDays = request.AdjustmentDays,
            Reason = request.Reason.Trim()
        };
        db.LeaveSettlements.Add(settlement);
        await db.SaveChangesAsync();

        return await db.LeaveSettlements
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .Where(x => x.Id == settlement.Id)
            .Select(x => x.ToDto())
            .FirstAsync();
    }
}

public static class SettlementMappings
{
    public static LeaveBalanceDto ToDto(this LeaveBalance balance) =>
        new(balance.Id, balance.EmployeeId, balance.Employee.FullName, balance.LeaveTypeId, balance.LeaveType.Name, balance.EntitledDays, balance.UsedDays, balance.AdjustedDays, balance.AvailableDays);

    public static SettlementDto ToDto(this LeaveSettlement settlement) =>
        new(settlement.Id, settlement.EmployeeId, settlement.Employee.FullName, settlement.LeaveTypeId, settlement.LeaveType.Name, settlement.AdjustmentDays, settlement.Reason, settlement.CreatedAtUtc);
}
