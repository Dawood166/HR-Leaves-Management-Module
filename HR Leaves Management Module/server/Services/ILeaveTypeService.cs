using HrLeaves.Api.Dtos;

namespace HrLeaves.Api.Services;

public interface ILeaveTypeService
{
    Task<IReadOnlyList<LeaveTypeDto>> GetAsync();
    Task<LeaveTypeDto> CreateAsync(UpsertLeaveTypeRequest request);
    Task<LeaveTypeDto> UpdateAsync(int id, UpsertLeaveTypeRequest request);
}
