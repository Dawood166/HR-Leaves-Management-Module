namespace HrLeaves.Api.Models;

public sealed class LeaveBalance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;
    public decimal EntitledDays { get; set; }
    public decimal UsedDays { get; set; }
    public decimal AdjustedDays { get; set; }
    public decimal AvailableDays => EntitledDays + AdjustedDays - UsedDays;
}
