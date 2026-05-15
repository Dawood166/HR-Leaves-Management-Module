using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(LeaveDbContext db)
    {
        if (await db.Employees.AnyAsync())
        {
            return;
        }

        var employees = new[]
        {
            new Employee { FullName = "Ayesha Khan", Email = "ayesha.khan@solvefy.io", Department = "Engineering", HireDate = DateTime.UtcNow.AddYears(-2) },
            new Employee { FullName = "Hamza Malik", Email = "hamza.malik@solvefy.io", Department = "Operations", HireDate = DateTime.UtcNow.AddMonths(-10) }
        };

        var types = new[]
        {
            new LeaveType { Name = "Vacation", DefaultDays = 18, IsAccrued = true, AccrualRatePerMonth = 1.5m },
            new LeaveType { Name = "Sick", DefaultDays = 10, IsAccrued = false, AccrualRatePerMonth = 0m },
            new LeaveType { Name = "Maternity", DefaultDays = 90, IsAccrued = false, AccrualRatePerMonth = 0m }
        };

        db.Employees.AddRange(employees);
        db.LeaveTypes.AddRange(types);
        await db.SaveChangesAsync();

        foreach (var employee in employees)
        {
            foreach (var type in types)
            {
                var months = Math.Max(1, ((DateTime.UtcNow.Year - employee.HireDate.Year) * 12) + DateTime.UtcNow.Month - employee.HireDate.Month);
                var entitled = type.IsAccrued ? Math.Min(type.DefaultDays, months * type.AccrualRatePerMonth) : type.DefaultDays;
                db.LeaveBalances.Add(new LeaveBalance
                {
                    EmployeeId = employee.Id,
                    LeaveTypeId = type.Id,
                    EntitledDays = entitled,
                    UsedDays = 0,
                    AdjustedDays = 0
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
