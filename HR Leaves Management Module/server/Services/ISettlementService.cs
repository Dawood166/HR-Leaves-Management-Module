using HrLeaves.Api.Dtos;

namespace HrLeaves.Api.Services;

public interface ISettlementService
{
    Task<IReadOnlyList<LeaveBalanceDto>> GetBalancesAsync(int? employeeId);
    Task<IReadOnlyList<SettlementDto>> GetSettlementsAsync(int? employeeId);
    Task<SettlementDto> CreateAsync(CreateSettlementRequest request);
}
