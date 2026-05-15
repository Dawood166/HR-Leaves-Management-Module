using HrLeaves.Api.Data;
using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Services;

public sealed class LeaveRequestService(LeaveDbContext db, ILeaveCalculator calculator) : ILeaveRequestService
{
    public async Task<IReadOnlyList<LeaveRequestDto>> SearchAsync(int? employeeId, LeaveRequestStatus? status, int? leaveTypeId, DateTime? from, DateTime? to, string? sort)
    {
        var query = db.LeaveRequests
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .AsNoTracking()
            .AsQueryable();

        if (employeeId is not null) query = query.Where(x => x.EmployeeId == employeeId);
        if (status is not null) query = query.Where(x => x.Status == status);
        if (leaveTypeId is not null) query = query.Where(x => x.LeaveTypeId == leaveTypeId);
        if (from is not null) query = query.Where(x => x.EndDate.Date >= from.Value.Date);
        if (to is not null) query = query.Where(x => x.StartDate.Date <= to.Value.Date);

        query = sort?.ToLowerInvariant() switch
        {
            "start-desc" => query.OrderByDescending(x => x.StartDate),
            "type" => query.OrderBy(x => x.LeaveType.Name).ThenByDescending(x => x.CreatedAtUtc),
            "status" => query.OrderBy(x => x.Status).ThenByDescending(x => x.CreatedAtUtc),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };

        return await query.Select(x => x.ToDto()).ToListAsync();
    }

    public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequest request)
    {
        if (request.StartDate.Date > request.EndDate.Date)
        {
            throw new InvalidOperationException("StartDate must be less than or equal to EndDate.");
        }

        var employeeExists = await db.Employees.AnyAsync(x => x.Id == request.EmployeeId);
        if (!employeeExists)
        {
            throw new InvalidOperationException("Employee not found.");
        }

        var leaveType = await db.LeaveTypes.FirstOrDefaultAsync(x => x.Id == request.LeaveTypeId && x.IsActive);
        if (leaveType is null)
        {
            throw new InvalidOperationException("Active leave type not found.");
        }

        var days = calculator.CountBusinessDays(request.StartDate, request.EndDate);
        if (days <= 0)
        {
            throw new InvalidOperationException("Selected date range contains no working days.");
        }

        await EnsureNoOverlapAsync(request.EmployeeId, request.StartDate, request.EndDate);

        var balance = await db.LeaveBalances.FirstOrDefaultAsync(x =>
            x.EmployeeId == request.EmployeeId && x.LeaveTypeId == request.LeaveTypeId);
        if (balance is null || balance.AvailableDays < days)
        {
            throw new InvalidOperationException("Insufficient leave balance.");
        }

        var entity = new LeaveRequest
        {
            EmployeeId = request.EmployeeId,
            LeaveTypeId = request.LeaveTypeId,
            StartDate = request.StartDate.Date,
            EndDate = request.EndDate.Date,
            DaysRequested = days,
            Reason = request.Reason.Trim()
        };

        db.LeaveRequests.Add(entity);
        await db.SaveChangesAsync();
        return await GetDtoAsync(entity.Id);
    }

    public async Task<LeaveRequestDto> ApproveAsync(int id)
    {
        var request = await GetTrackedAsync(id);
        if (request.Status != LeaveRequestStatus.Pending)
        {
            throw new InvalidOperationException("Only pending requests can be approved.");
        }

        await EnsureNoOverlapAsync(request.EmployeeId, request.StartDate, request.EndDate, request.Id, approvedOnly: true);

        var balance = await db.LeaveBalances.FirstAsync(x => x.EmployeeId == request.EmployeeId && x.LeaveTypeId == request.LeaveTypeId);
        if (balance.AvailableDays < request.DaysRequested)
        {
            throw new InvalidOperationException("Insufficient leave balance.");
        }

        balance.UsedDays += request.DaysRequested;
        request.Status = LeaveRequestStatus.Approved;
        request.DecidedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await GetDtoAsync(id);
    }

    public async Task<LeaveRequestDto> RejectAsync(int id, string? comment)
    {
        var request = await GetTrackedAsync(id);
        if (request.Status != LeaveRequestStatus.Pending)
        {
            throw new InvalidOperationException("Only pending requests can be rejected.");
        }

        request.Status = LeaveRequestStatus.Rejected;
        request.RejectionComment = comment?.Trim();
        request.DecidedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await GetDtoAsync(id);
    }

    public async Task<LeaveRequestDto> CancelAsync(int id)
    {
        var request = await GetTrackedAsync(id);
        if (request.Status == LeaveRequestStatus.Cancelled)
        {
            throw new InvalidOperationException("Request is already cancelled.");
        }

        if (request.Status == LeaveRequestStatus.Approved)
        {
            var balance = await db.LeaveBalances.FirstAsync(x => x.EmployeeId == request.EmployeeId && x.LeaveTypeId == request.LeaveTypeId);
            balance.UsedDays -= request.DaysRequested;
        }

        request.Status = LeaveRequestStatus.Cancelled;
        request.DecidedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await GetDtoAsync(id);
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> BulkDecisionAsync(BulkDecisionRequest request)
    {
        var results = new List<LeaveRequestDto>();
        foreach (var id in request.RequestIds.Distinct())
        {
            results.Add(request.Decision switch
            {
                LeaveRequestStatus.Approved => await ApproveAsync(id),
                LeaveRequestStatus.Rejected => await RejectAsync(id, request.Comment),
                _ => throw new InvalidOperationException("Bulk decision supports only Approved or Rejected.")
            });
        }

        return results;
    }

    private async Task EnsureNoOverlapAsync(int employeeId, DateTime start, DateTime end, int? exceptId = null, bool approvedOnly = false)
    {
        var statuses = approvedOnly
            ? new[] { LeaveRequestStatus.Approved }
            : [LeaveRequestStatus.Pending, LeaveRequestStatus.Approved];

        var hasOverlap = await db.LeaveRequests.AnyAsync(x =>
            x.EmployeeId == employeeId &&
            statuses.Contains(x.Status) &&
            (!exceptId.HasValue || x.Id != exceptId.Value) &&
            x.StartDate.Date <= end.Date &&
            x.EndDate.Date >= start.Date);

        if (hasOverlap)
        {
            throw new InvalidOperationException("Leave request overlaps an existing request.");
        }
    }

    private async Task<LeaveRequest> GetTrackedAsync(int id) =>
        await db.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id)
        ?? throw new InvalidOperationException("Leave request not found.");

    private async Task<LeaveRequestDto> GetDtoAsync(int id) =>
        await db.LeaveRequests
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => x.ToDto())
            .FirstAsync();
}

public static class LeaveRequestMappings
{
    public static LeaveRequestDto ToDto(this LeaveRequest request) =>
        new(
            request.Id,
            request.EmployeeId,
            request.Employee.FullName,
            request.LeaveTypeId,
            request.LeaveType.Name,
            request.StartDate,
            request.EndDate,
            request.DaysRequested,
            request.Reason,
            request.Status,
            request.RejectionComment,
            request.CreatedAtUtc);
}
