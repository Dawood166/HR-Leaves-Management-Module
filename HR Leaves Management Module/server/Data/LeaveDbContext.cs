using HrLeaves.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HrLeaves.Api.Data;

public sealed class LeaveDbContext(DbContextOptions<LeaveDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveSettlement> LeaveSettlements => Set<LeaveSettlement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(180).IsRequired();
            entity.Property(x => x.Department).HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(80).IsRequired();
            entity.Property(x => x.AccrualRatePerMonth).HasPrecision(8, 2);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.Property(x => x.EntitledDays).HasPrecision(8, 2);
            entity.Property(x => x.UsedDays).HasPrecision(8, 2);
            entity.Property(x => x.AdjustedDays).HasPrecision(8, 2);
            entity.HasIndex(x => new { x.EmployeeId, x.LeaveTypeId }).IsUnique();
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(x => x.DaysRequested).HasPrecision(8, 2);
            entity.Property(x => x.Reason).HasMaxLength(500).IsRequired();
            entity.Property(x => x.RejectionComment).HasMaxLength(500);
            entity.HasIndex(x => new { x.EmployeeId, x.Status, x.StartDate, x.EndDate });
        });

        modelBuilder.Entity<LeaveSettlement>(entity =>
        {
            entity.Property(x => x.AdjustmentDays).HasPrecision(8, 2);
            entity.Property(x => x.Reason).HasMaxLength(500).IsRequired();
        });
    }
}
