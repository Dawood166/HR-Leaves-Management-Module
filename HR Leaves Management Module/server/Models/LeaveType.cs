namespace HrLeaves.Api.Models;

public sealed class LeaveType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int DefaultDays { get; set; }
    public bool IsAccrued { get; set; }
    public decimal AccrualRatePerMonth { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = [];
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
}
