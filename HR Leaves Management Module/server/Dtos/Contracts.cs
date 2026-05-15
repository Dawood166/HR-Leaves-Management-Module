using HrLeaves.Api.Models;

namespace HrLeaves.Api.Dtos;

public sealed record EmployeeDto(int Id, string FullName, string Email, string Department, DateTime HireDate);
public sealed record LeaveTypeDto(int Id, string Name, int DefaultDays, bool IsAccrued, decimal AccrualRatePerMonth, bool IsActive);
public sealed record UpsertLeaveTypeRequest(string Name, int DefaultDays, bool IsAccrued, decimal AccrualRatePerMonth, bool IsActive);
public sealed record LeaveBalanceDto(int Id, int EmployeeId, string EmployeeName, int LeaveTypeId, string LeaveTypeName, decimal EntitledDays, decimal UsedDays, decimal AdjustedDays, decimal AvailableDays);
public sealed record LeaveRequestDto(int Id, int EmployeeId, string EmployeeName, int LeaveTypeId, string LeaveTypeName, DateTime StartDate, DateTime EndDate, decimal DaysRequested, string Reason, LeaveRequestStatus Status, string? RejectionComment, DateTime CreatedAtUtc);
public sealed record CreateLeaveRequest(int EmployeeId, int LeaveTypeId, DateTime StartDate, DateTime EndDate, string Reason);
public sealed record RejectLeaveRequest(string? Comment);
public sealed record BulkDecisionRequest(IReadOnlyList<int> RequestIds, LeaveRequestStatus Decision, string? Comment);
public sealed record CreateSettlementRequest(int EmployeeId, int LeaveTypeId, decimal AdjustmentDays, string Reason);
public sealed record SettlementDto(int Id, int EmployeeId, string EmployeeName, int LeaveTypeId, string LeaveTypeName, decimal AdjustmentDays, string Reason, DateTime CreatedAtUtc);
public sealed record ApiError(string Message);
