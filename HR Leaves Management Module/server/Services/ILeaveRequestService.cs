using HrLeaves.Api.Dtos;
using HrLeaves.Api.Models;

namespace HrLeaves.Api.Services;

public interface ILeaveRequestService
{
    Task<IReadOnlyList<LeaveRequestDto>> SearchAsync(int? employeeId, LeaveRequestStatus? status, int? leaveTypeId, DateTime? from, DateTime? to, string? sort);
    Task<LeaveRequestDto> CreateAsync(CreateLeaveRequest request);
    Task<LeaveRequestDto> ApproveAsync(int id);
    Task<LeaveRequestDto> RejectAsync(int id, string? comment);
    Task<LeaveRequestDto> CancelAsync(int id);
    Task<IReadOnlyList<LeaveRequestDto>> BulkDecisionAsync(BulkDecisionRequest request);
}
