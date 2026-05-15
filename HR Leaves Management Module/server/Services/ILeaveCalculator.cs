namespace HrLeaves.Api.Services;

public interface ILeaveCalculator
{
    decimal CountBusinessDays(DateTime startDate, DateTime endDate);
}
